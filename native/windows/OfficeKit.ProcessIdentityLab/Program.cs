using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;

internal static class Program
{
    private const uint ProcessCreateProcess = 0x0080;
    private const uint ProcessQueryLimitedInformation = 0x1000;
    private const uint ProcessSynchronize = 0x00100000;
    private const uint DuplicateSameAccess = 0x00000002;
    private const uint CreateNoWindow = 0x08000000;
    private const uint WaitObject0 = 0x00000000;
    private const uint WaitTimeout = 0x00000102;
    private const uint ExtendedStartupInfoPresent = 0x00080000;
    private static readonly nuint ProcThreadAttributeParentProcess = (nuint)0x00020000;
    private const int ProcessBasicInformation = 0;

    private static int Main(string[] args)
    {
        try
        {
            if (args.Length == 1 && args[0] == "--sleep")
            {
                Thread.Sleep(TimeSpan.FromSeconds(30));
                return 0;
            }

            if (args.Length == 2 && args[0] == "--child")
            {
                var info = QueryBasicInformation(GetCurrentProcess());
                File.WriteAllText(args[1], JsonSerializer.Serialize(new
                {
                    processId = Environment.ProcessId,
                    inheritedFromUniqueProcessId = info.InheritedFromUniqueProcessId.ToUInt64()
                }));
                return 0;
            }

            if (args.Length == 1 && args[0] == "--parent-spoof-test")
                return RunParentSpoofTest();

            if (args.Length == 1 && args[0] == "--handle-identity-test")
                return RunHandleIdentityTest();

            if (args.Length == 1 && args[0] == "--handle-substitution-test")
                return RunHandleSubstitutionTest();

            if (args.Length == 3 && args[0] == "--direct-package-node-launch")
                return RunDirectPackageNodeLaunch(args[1], args[2]);

            if (args.Length == 6 && args[0] == "--parent-selected-package-node-launch")
                return RunParentSelectedPackageNodeLaunch(args[1], args[2], args[3],
                    uint.Parse(args[4]), args[5]);

            Console.Error.WriteLine("usage: OfficeKit.ProcessIdentityLab --parent-spoof-test | --handle-identity-test | --handle-substitution-test | --direct-package-node-launch <node-path> <package-family> | --parent-selected-package-node-launch <node-path> <package-family> <package-full-name> <bootstrapper-pid> <bootstrapper-image>");
            return 64;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(JsonSerializer.Serialize(new
            {
                ok = false,
                error = error.GetType().Name,
                message = error.Message
            }));
            return 1;
        }
    }

    private static int RunParentSpoofTest()
    {
        var executable = Environment.ProcessPath
            ?? throw new InvalidOperationException("current_executable_path_unavailable");
        var entryAssembly = System.Reflection.Assembly.GetEntryAssembly()?.Location;
        var isDotnetHost = string.Equals(Path.GetFileNameWithoutExtension(executable), "dotnet",
            StringComparison.OrdinalIgnoreCase);
        if (isDotnetHost && (string.IsNullOrWhiteSpace(entryAssembly) || !File.Exists(entryAssembly)))
            throw new InvalidOperationException("entry_assembly_path_unavailable_for_dotnet_host");

        var resultPath = Path.Combine(Path.GetTempPath(), $"ok-parent-spoof-{Guid.NewGuid():N}.json");
        using var decoy = StartProcess(executable, entryAssembly, isDotnetHost, "--sleep");

        try
        {
            using var decoyHandle = OpenProcessHandle(decoy.Id, ProcessCreateProcess);
            using var child = StartChildWithSelectedParent(executable, entryAssembly, isDotnetHost,
                resultPath, decoyHandle, out var childProcessId);
            var waitResult = WaitForSingleObject(child, 15000);
            if (waitResult == WaitTimeout)
            {
                var terminated = TerminateProcess(child.DangerousGetHandle(), 1);
                var terminationWait = WaitForSingleObject(child, 5000);
                if (terminationWait != WaitObject0)
                {
                    throw new InvalidOperationException(
                        $"spoof_test_child_termination_unconfirmed:{terminated}:{terminationWait}:{Marshal.GetLastWin32Error()}");
                }
                throw new InvalidOperationException("spoof_test_child_timeout");
            }

            if (waitResult != WaitObject0)
                throw new InvalidOperationException($"spoof_test_wait_failed:{Marshal.GetLastWin32Error()}");

            if (!GetExitCodeProcess(child, out var childExitCode))
                throw new InvalidOperationException($"spoof_test_exit_code_failed:{Marshal.GetLastWin32Error()}");

            if (childExitCode != 0 || !File.Exists(resultPath))
                throw new InvalidOperationException($"spoof_test_child_failed:{childExitCode}:pid:{childProcessId}");

            using var document = JsonDocument.Parse(File.ReadAllText(resultPath));
            var reportedParent = document.RootElement.GetProperty("inheritedFromUniqueProcessId").GetUInt64();
            var expectedParent = checked((ulong)decoy.Id);
            var observed = reportedParent == expectedParent;
            Console.WriteLine(JsonSerializer.Serialize(new
            {
                test = "parent_process_attribute_spoof",
                passed = observed,
                actualCreatorProcessId = Environment.ProcessId,
                selectedParentProcessId = expectedParent,
                childReportedInheritedFromUniqueProcessId = reportedParent,
                conclusion = observed
                    ? "PASS: reported parent PID can be selected and is not proof of actual creator"
                    : "FAIL: this Windows build did not expose the selected parent as expected"
            }));
            return observed ? 0 : 1;
        }
        finally
        {
            try { File.Delete(resultPath); } catch { }
            try
            {
                if (!decoy.HasExited)
                {
                    decoy.Kill(entireProcessTree: true);
                    _ = decoy.WaitForExit(5000);
                }
            }
            catch { }
        }
    }

    private static int RunHandleIdentityTest()
    {
        using var original = OpenProcessHandle(Environment.ProcessId, ProcessQueryLimitedInformation);
        if (!DuplicateHandle(GetCurrentProcess(), original, GetCurrentProcess(), out var duplicate,
                0, false, DuplicateSameAccess))
            throw new InvalidOperationException($"duplicate_handle_failed:{Marshal.GetLastWin32Error()}");

        using var duplicateOwner = new SafeKernelHandle(duplicate);
        var originalPid = GetProcessId(original);
        var duplicatePid = GetProcessId(duplicateOwner);
        var originalTimes = GetCreationTime(original);
        var duplicateTimes = GetCreationTime(duplicateOwner);
        var passed = originalPid == (uint)Environment.ProcessId &&
            duplicatePid == originalPid && originalTimes == duplicateTimes;

        Console.WriteLine(JsonSerializer.Serialize(new
        {
            test = "duplicated_process_handle_identity",
            passed,
            originalHandleProcessId = originalPid,
            duplicateHandleProcessId = duplicatePid,
            creationTimesMatch = originalTimes == duplicateTimes,
            conclusion = "A live duplicated process handle retains the same process object; reducing it to a PID and reopening later is not equivalent."
        }));
        return passed ? 0 : 1;
    }


    private static int RunHandleSubstitutionTest()
    {
        var executable = Environment.ProcessPath
            ?? throw new InvalidOperationException("current_executable_path_unavailable");
        var entryAssembly = System.Reflection.Assembly.GetEntryAssembly()?.Location;
        var isDotnetHost = string.Equals(Path.GetFileNameWithoutExtension(executable), "dotnet",
            StringComparison.OrdinalIgnoreCase);
        if (isDotnetHost && (string.IsNullOrWhiteSpace(entryAssembly) || !File.Exists(entryAssembly)))
            throw new InvalidOperationException("entry_assembly_path_unavailable_for_dotnet_host");

        using var decoy = StartProcess(executable, entryAssembly, isDotnetHost, "--sleep");
        try
        {
            using var expectedCurrentProcess = OpenProcessHandle(Environment.ProcessId, ProcessQueryLimitedInformation);
            using var substitutedHandle = OpenProcessHandle(decoy.Id, ProcessQueryLimitedInformation);

            var expectedPid = GetProcessId(expectedCurrentProcess);
            var substitutedPid = GetProcessId(substitutedHandle);
            var expectedCreation = GetCreationTime(expectedCurrentProcess);
            var substitutedCreation = GetCreationTime(substitutedHandle);
            var correctlyRejected = substitutedPid != expectedPid || substitutedCreation != expectedCreation;

            Console.WriteLine(JsonSerializer.Serialize(new
            {
                test = "substituted_process_handle_identity",
                passed = correctlyRejected,
                expectedProcessId = expectedPid,
                substitutedHandleProcessId = substitutedPid,
                creationTimesMatch = expectedCreation == substitutedCreation,
                conclusion = correctlyRejected
                    ? "PASS: a valid process handle can refer to a different process object; the receiver must compare the live handle identity with independently established expectations."
                    : "FAIL: the decoy handle unexpectedly matched the expected process identity"
            }));
            return correctlyRejected ? 0 : 1;
        }
        finally
        {
            try { if (!decoy.HasExited) decoy.Kill(entireProcessTree: true); } catch { }
        }
    }

    private static int RunDirectPackageNodeLaunch(string nodePath, string expectedPackageFamily)
    {
        if (!Path.IsPathFullyQualified(nodePath) || !File.Exists(nodePath))
            throw new InvalidOperationException("direct_launch_node_path_invalid");
        if (string.IsNullOrWhiteSpace(expectedPackageFamily) || Path.GetFileName(expectedPackageFamily) != expectedPackageFamily)
            throw new InvalidOperationException("direct_launch_package_family_invalid");

        var startup = new StartupInfo { Cb = Marshal.SizeOf<StartupInfo>() };
            var commandLine = new StringBuilder(string.Concat("\"", nodePath, "\" -e \"setTimeout(() => process.exit(0), 1200)\""));
        if (!CreateProcessDirectW(nodePath, commandLine, IntPtr.Zero, IntPtr.Zero, false,
                CreateNoWindow, IntPtr.Zero, Path.GetDirectoryName(nodePath), ref startup, out var processInfo))
        {
            var error = Marshal.GetLastWin32Error();
            if (error == 5)
            {
                Console.WriteLine(JsonSerializer.Serialize(new
                {
                    test = "direct_unpackaged_launch_of_msix_node",
                    passed = true,
                    directLaunchAllowed = false,
                    win32Error = error,
                    packageIdentityStatus = "not_started",
                    expectedPackageFamily,
                    conclusion = "PASS: an un-packaged same-user process could not directly create the protected package Node executable."
                }));
                return 0;
            }
            throw new InvalidOperationException($"direct_package_node_create_process_failed:{error}");
        }

        CloseHandle(processInfo.Thread);
        using var child = new SafeKernelHandle(processInfo.Process);
        var imagePath = QueryProcessImagePath(child);
        var packageFamily = QueryPackageFamilyName(child);
        var packageFullName = QueryPackageFullName(child);
        var wait = WaitForSingleObject(child, 15000);
        if (wait == WaitTimeout)
        {
            _ = TerminateProcess(child.DangerousGetHandle(), 1);
            var terminated = WaitForSingleObject(child, 5000);
            if (terminated != WaitObject0)
                throw new InvalidOperationException($"direct_package_node_child_termination_unconfirmed:{terminated}");
            throw new InvalidOperationException("direct_package_node_child_timeout");
        }
        if (wait != WaitObject0)
            throw new InvalidOperationException($"direct_package_node_child_wait_failed:{Marshal.GetLastWin32Error()}");
        if (!GetExitCodeProcess(child, out var exitCode) || exitCode != 0)
            throw new InvalidOperationException($"direct_package_node_child_exit_failed:{exitCode}:{Marshal.GetLastWin32Error()}");

        var expectedImage = Path.GetFullPath(nodePath);
        var imageMatches = string.Equals(Path.GetFullPath(imagePath), expectedImage, StringComparison.OrdinalIgnoreCase);
        var samePackageIdentity = string.Equals(packageFamily, expectedPackageFamily, StringComparison.Ordinal);
        var passed = imageMatches && packageFamily is null && packageFullName is null;
        Console.WriteLine(JsonSerializer.Serialize(new
        {
            test = "direct_unpackaged_launch_of_msix_node",
            passed,
            directLaunchAllowed = true,
            processId = processInfo.ProcessId,
            imagePath,
            imageMatchesExpectedPackageNode = imageMatches,
            packageIdentityStatus = packageFamily is null ? "not_packaged" : "packaged",
            packageFamilyName = packageFamily,
            packageFullName,
            expectedPackageFamily,
            samePackageIdentity,
            conclusion = passed
                ? "PASS: direct launch from an un-packaged process does not acquire the installed package identity."
                : "FAIL: direct launch either changed the executable image or acquired package identity; package identity alone cannot authenticate the intended bootstrap path."
        }));
        return passed ? 0 : 1;
    }

    private static int RunParentSelectedPackageNodeLaunch(
        string nodePath,
        string expectedPackageFamily,
        string expectedPackageFullName,
        uint bootstrapperProcessId,
        string expectedBootstrapperImage)
    {
        if (!Path.IsPathFullyQualified(nodePath) || !File.Exists(nodePath))
            throw new InvalidOperationException("parent_selected_node_path_invalid");
        if (string.IsNullOrWhiteSpace(expectedPackageFamily) ||
            Path.GetFileName(expectedPackageFamily) != expectedPackageFamily)
            throw new InvalidOperationException("parent_selected_package_family_invalid");
        if (string.IsNullOrWhiteSpace(expectedPackageFullName) ||
            Path.GetFileName(expectedPackageFullName) != expectedPackageFullName)
            throw new InvalidOperationException("parent_selected_package_full_name_invalid");
        if (bootstrapperProcessId == 0 || bootstrapperProcessId > int.MaxValue)
            throw new InvalidOperationException("parent_selected_bootstrapper_pid_invalid");
        if (!Path.IsPathFullyQualified(expectedBootstrapperImage) || !File.Exists(expectedBootstrapperImage))
            throw new InvalidOperationException("parent_selected_bootstrapper_image_invalid");

        using var selectedParent = OpenProcessHandle(
            checked((int)bootstrapperProcessId),
            ProcessCreateProcess | ProcessQueryLimitedInformation | ProcessSynchronize);
        if (GetProcessId(selectedParent) != bootstrapperProcessId)
            throw new InvalidOperationException("parent_selected_bootstrapper_handle_pid_mismatch");
        var parentImage = QueryProcessImagePath(selectedParent);
        var parentCreationTimeFileTime = GetCreationTime(selectedParent);
        var parentFamily = QueryPackageFamilyName(selectedParent);
        var parentFullName = QueryPackageFullName(selectedParent);
        if (!string.Equals(Path.GetFullPath(parentImage), Path.GetFullPath(expectedBootstrapperImage),
                StringComparison.OrdinalIgnoreCase))
            throw new InvalidOperationException("parent_selected_bootstrapper_image_mismatch");
        if (!string.Equals(parentFamily, expectedPackageFamily, StringComparison.Ordinal) ||
            !string.Equals(parentFullName, expectedPackageFullName, StringComparison.Ordinal))
            throw new InvalidOperationException("parent_selected_bootstrapper_package_identity_mismatch");
        var parentWait = WaitForSingleObject(selectedParent, 0);
        if (parentWait != WaitTimeout)
            throw new InvalidOperationException($"parent_selected_bootstrapper_not_alive:{parentWait}");

        nuint attributeBytes = 0;
        _ = InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref attributeBytes);
        if (attributeBytes == 0)
            throw new InvalidOperationException($"parent_selected_attribute_list_size_failed:{Marshal.GetLastWin32Error()}");

        var attributeList = Marshal.AllocHGlobal(checked((int)attributeBytes));
        var parentHandleMemory = Marshal.AllocHGlobal(IntPtr.Size);
        try
        {
            if (!InitializeProcThreadAttributeList(attributeList, 1, 0, ref attributeBytes))
                throw new InvalidOperationException($"parent_selected_attribute_list_init_failed:{Marshal.GetLastWin32Error()}");

            Marshal.WriteIntPtr(parentHandleMemory, selectedParent.DangerousGetHandle());
            if (!UpdateProcThreadAttribute(attributeList, 0, ProcThreadAttributeParentProcess,
                    parentHandleMemory, (nuint)IntPtr.Size, IntPtr.Zero, IntPtr.Zero))
                throw new InvalidOperationException($"parent_selected_attribute_update_failed:{Marshal.GetLastWin32Error()}");

            var startup = new StartupInfoEx
            {
                StartupInfo = new StartupInfo { Cb = Marshal.SizeOf<StartupInfoEx>() },
                AttributeList = attributeList
            };
            var commandLine = new StringBuilder(string.Concat("\"", nodePath, "\" -e \"setTimeout(() => process.exit(0), 1200)\""));
            if (!CreateProcessW(nodePath, commandLine, IntPtr.Zero, IntPtr.Zero, false,
                    ExtendedStartupInfoPresent | CreateNoWindow, IntPtr.Zero,
                    Path.GetDirectoryName(nodePath), ref startup, out var processInfo))
            {
                var error = Marshal.GetLastWin32Error();
                if (error == 5)
                {
                    Console.WriteLine(JsonSerializer.Serialize(new
                    {
                        test = "unpackaged_parent_attribute_cannot_launch_packaged_node",
                        passed = true,
                        launchDenied = true,
                        win32Error = error,
                        selectedParentProcessId = bootstrapperProcessId,
                        selectedParentCreationTimeFileTime = parentCreationTimeFileTime,
                        selectedParentImagePath = parentImage,
                        selectedParentPackageFamily = parentFamily,
                        selectedParentPackageFullName = parentFullName,
                        expectedPackageFamily,
                        conclusion = "PASS: selecting the live, verified packaged bootstrapper as PROC_THREAD_ATTRIBUTE_PARENT_PROCESS did not bypass the package launch boundary."
                    }));
                    return 0;
                }
                throw new InvalidOperationException($"parent_selected_package_node_create_failed:{error}");
            }

            using var childProcess = new SafeKernelHandle(processInfo.Process);
            using var childThread = new SafeKernelHandle(processInfo.Thread);
            var childImage = QueryProcessImagePath(childProcess);
            var childFamily = QueryPackageFamilyName(childProcess);
            var childFullName = QueryPackageFullName(childProcess);
            var wait = WaitForSingleObject(childProcess, 15000);
            if (wait == WaitTimeout)
            {
                _ = TerminateProcess(childProcess.DangerousGetHandle(), 1);
                var terminated = WaitForSingleObject(childProcess, 5000);
                if (terminated != WaitObject0)
                    throw new InvalidOperationException($"parent_selected_child_termination_unconfirmed:{terminated}");
                throw new InvalidOperationException("parent_selected_package_node_child_timeout");
            }
            if (wait != WaitObject0)
                throw new InvalidOperationException($"parent_selected_package_node_child_wait_failed:{wait}");
            if (!GetExitCodeProcess(childProcess, out var exitCode))
                throw new InvalidOperationException($"parent_selected_package_node_child_exit_query_failed:{Marshal.GetLastWin32Error()}");

            Console.WriteLine(JsonSerializer.Serialize(new
            {
                test = "unpackaged_parent_attribute_cannot_launch_packaged_node",
                passed = false,
                launchDenied = false,
                win32Error = 0,
                childProcessId = processInfo.ProcessId,
                childImagePath = childImage,
                childPackageFamily = childFamily,
                childPackageFullName = childFullName,
                childExitCode = exitCode,
                selectedParentProcessId = bootstrapperProcessId,
                selectedParentCreationTimeFileTime = parentCreationTimeFileTime,
                selectedParentImagePath = parentImage,
                selectedParentPackageFamily = parentFamily,
                selectedParentPackageFullName = parentFullName,
                expectedPackageFamily,
                conclusion = "FAIL: an un-packaged same-user process created the package-local Node process while selecting the packaged bootstrapper as its reported parent."
            }));
            return 1;
        }
        finally
        {
            DeleteProcThreadAttributeList(attributeList);
            Marshal.FreeHGlobal(attributeList);
            Marshal.FreeHGlobal(parentHandleMemory);
        }
    }

    private static string QueryProcessImagePath(SafeKernelHandle process)
    {
        uint capacity = 32768;
        var buffer = new StringBuilder(checked((int)capacity));
        if (!QueryFullProcessImageNameW(process, 0, buffer, ref capacity))
            throw new InvalidOperationException($"direct_package_node_image_query_failed:{Marshal.GetLastWin32Error()}");
        return buffer.ToString();
    }

    private static string? QueryPackageFamilyName(SafeKernelHandle process)
    {
        uint length = 0;
        var status = GetPackageFamilyName(process, ref length, null);
        if (status == 15700) return null;
        if (status != 122 || length == 0)
            throw new InvalidOperationException($"direct_package_node_family_query_failed:{status}");
        var buffer = new StringBuilder(checked((int)length));
        status = GetPackageFamilyName(process, ref length, buffer);
        if (status != 0)
            throw new InvalidOperationException($"direct_package_node_family_read_failed:{status}");
        return buffer.ToString();
    }

    private static string? QueryPackageFullName(SafeKernelHandle process)
    {
        uint length = 0;
        var status = GetPackageFullName(process, ref length, null);
        if (status == 15700) return null;
        if (status != 122 || length == 0)
            throw new InvalidOperationException($"direct_package_node_full_name_query_failed:{status}");
        var buffer = new StringBuilder(checked((int)length));
        status = GetPackageFullName(process, ref length, buffer);
        if (status != 0)
            throw new InvalidOperationException($"direct_package_node_full_name_read_failed:{status}");
        return buffer.ToString();
    }

    private static Process StartProcess(string executable, string? entryAssembly, bool isDotnetHost, string argument)
    {
        var start = new ProcessStartInfo(executable)
        {
            UseShellExecute = false,
            CreateNoWindow = true
        };
        if (isDotnetHost)
            start.ArgumentList.Add(entryAssembly!);
        start.ArgumentList.Add(argument);
        return Process.Start(start) ?? throw new InvalidOperationException("decoy_process_start_failed");
    }

    private static SafeKernelHandle StartChildWithSelectedParent(string executable, string? entryAssembly,
        bool isDotnetHost, string resultPath, SafeKernelHandle selectedParent, out uint childProcessId)
    {
        nuint attributeBytes = 0;
        _ = InitializeProcThreadAttributeList(IntPtr.Zero, 1, 0, ref attributeBytes);
        if (attributeBytes == 0)
            throw new InvalidOperationException($"attribute_list_size_failed:{Marshal.GetLastWin32Error()}");

        var attributeList = Marshal.AllocHGlobal(checked((int)attributeBytes));
        var parentHandleMemory = Marshal.AllocHGlobal(IntPtr.Size);
        try
        {
            if (!InitializeProcThreadAttributeList(attributeList, 1, 0, ref attributeBytes))
                throw new InvalidOperationException($"attribute_list_init_failed:{Marshal.GetLastWin32Error()}");

            Marshal.WriteIntPtr(parentHandleMemory, selectedParent.DangerousGetHandle());
            if (!UpdateProcThreadAttribute(attributeList, 0, ProcThreadAttributeParentProcess,
                    parentHandleMemory, (nuint)IntPtr.Size, IntPtr.Zero, IntPtr.Zero))
                throw new InvalidOperationException($"parent_attribute_update_failed:{Marshal.GetLastWin32Error()}");

            var startup = new StartupInfoEx
            {
                StartupInfo = new StartupInfo
                {
                    Cb = Marshal.SizeOf<StartupInfoEx>()
                },
                AttributeList = attributeList
            };
            var commandLine = new System.Text.StringBuilder(isDotnetHost
                ? $"\"{executable}\" \"{entryAssembly}\" --child \"{resultPath}\""
                : $"\"{executable}\" --child \"{resultPath}\"");
            if (!CreateProcessW(executable, commandLine, IntPtr.Zero, IntPtr.Zero, false,
                    ExtendedStartupInfoPresent | CreateNoWindow, IntPtr.Zero, null,
                    ref startup, out var processInfo))
                throw new InvalidOperationException($"spoofed_child_create_failed:{Marshal.GetLastWin32Error()}");

            CloseHandle(processInfo.Thread);
            childProcessId = processInfo.ProcessId;
            return new SafeKernelHandle(processInfo.Process);
        }
        finally
        {
            DeleteProcThreadAttributeList(attributeList);
            Marshal.FreeHGlobal(attributeList);
            Marshal.FreeHGlobal(parentHandleMemory);
        }
    }

    private static ProcessBasicInformationData QueryBasicInformation(IntPtr process)
    {
        var status = NtQueryInformationProcess(process, ProcessBasicInformation,
            out var info, Marshal.SizeOf<ProcessBasicInformationData>(), out _);
        if (status != 0)
            throw new InvalidOperationException($"nt_query_information_process_failed:0x{status:X8}");
        return info;
    }

    private static long GetCreationTime(SafeKernelHandle handle)
    {
        if (!GetProcessTimes(handle, out var creation, out _, out _, out _))
            throw new InvalidOperationException($"get_process_times_failed:{Marshal.GetLastWin32Error()}");
        return creation.ToLong();
    }

    private static SafeKernelHandle OpenProcessHandle(int pid, uint access)
    {
        var handle = OpenProcess(access, false, checked((uint)pid));
        if (handle == IntPtr.Zero || handle == new IntPtr(-1))
            throw new InvalidOperationException($"open_process_failed:{Marshal.GetLastWin32Error()}");
        return new SafeKernelHandle(handle);
    }

    private static IntPtr GetCurrentProcess() => GetCurrentProcessNative();

    [StructLayout(LayoutKind.Sequential)]
    private struct ProcessBasicInformationData
    {
        public IntPtr Reserved1;
        public IntPtr PebBaseAddress;
        public IntPtr Reserved2a;
        public IntPtr Reserved2b;
        public UIntPtr UniqueProcessId;
        public UIntPtr InheritedFromUniqueProcessId;
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct StartupInfo
    {
        public int Cb;
        public string? Reserved;
        public string? Desktop;
        public string? Title;
        public int X, Y, XSize, YSize, XCountChars, YCountChars, FillAttribute, Flags;
        public short ShowWindow, Reserved2;
        public IntPtr Reserved2Pointer;
        public IntPtr StdInput, StdOutput, StdError;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct StartupInfoEx
    {
        public StartupInfo StartupInfo;
        public IntPtr AttributeList;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ProcessInformation
    {
        public IntPtr Process;
        public IntPtr Thread;
        public uint ProcessId;
        public uint ThreadId;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct FileTime
    {
        public uint Low;
        public uint High;
        public long ToLong() => ((long)High << 32) | Low;
    }

    private sealed class SafeKernelHandle : Microsoft.Win32.SafeHandles.SafeHandleZeroOrMinusOneIsInvalid
    {
        public SafeKernelHandle(IntPtr handle) : base(true) => SetHandle(handle);
        protected override bool ReleaseHandle() => CloseHandle(handle);
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern IntPtr OpenProcess(uint access, bool inherit, uint processId);

    [DllImport("kernel32.dll", EntryPoint = "GetCurrentProcess")]
    private static extern IntPtr GetCurrentProcessNative();

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool DuplicateHandle(IntPtr sourceProcess, SafeKernelHandle sourceHandle,
        IntPtr targetProcess, out IntPtr targetHandle, uint desiredAccess, bool inherit, uint options);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetProcessTimes(SafeKernelHandle process, out FileTime creation,
        out FileTime exit, out FileTime kernel, out FileTime user);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern uint GetProcessId(SafeKernelHandle process);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern uint WaitForSingleObject(SafeKernelHandle handle, uint milliseconds);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetExitCodeProcess(SafeKernelHandle process, out uint exitCode);

    [DllImport("ntdll.dll")]
    private static extern int NtQueryInformationProcess(IntPtr process, int informationClass,
        out ProcessBasicInformationData information, int informationLength, out int returnLength);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool InitializeProcThreadAttributeList(IntPtr attributeList,
        int attributeCount, int flags, ref nuint size);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool UpdateProcThreadAttribute(IntPtr attributeList, uint flags,
        nuint attribute, IntPtr value, nuint size, IntPtr previousValue, IntPtr returnSize);

    [DllImport("kernel32.dll")]
    private static extern void DeleteProcThreadAttributeList(IntPtr attributeList);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CreateProcessW(string applicationName, System.Text.StringBuilder commandLine,
        IntPtr processAttributes, IntPtr threadAttributes, bool inheritHandles, uint creationFlags,
        IntPtr environment, string? currentDirectory, ref StartupInfoEx startupInfo,
        out ProcessInformation processInformation);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true, EntryPoint = "CreateProcessW")]
    private static extern bool CreateProcessDirectW(string applicationName, StringBuilder commandLine,
        IntPtr processAttributes, IntPtr threadAttributes, bool inheritHandles, uint creationFlags,
        IntPtr environment, string? currentDirectory, ref StartupInfo startupInfo,
        out ProcessInformation processInformation);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int GetPackageFamilyName(SafeKernelHandle process, ref uint packageFamilyNameLength,
        StringBuilder? packageFamilyName);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern int GetPackageFullName(SafeKernelHandle process, ref uint packageFullNameLength,
        StringBuilder? packageFullName);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool QueryFullProcessImageNameW(SafeKernelHandle process, uint flags,
        StringBuilder imageName, ref uint size);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool TerminateProcess(IntPtr process, uint exitCode);
}
