using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.Json;

internal static class Program
{
    private const uint ProcessCreateProcess = 0x0080;
    private const uint ProcessQueryLimitedInformation = 0x1000;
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

            Console.Error.WriteLine("usage: OfficeKit.ProcessIdentityLab --parent-spoof-test | --handle-identity-test | --handle-substitution-test");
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

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool TerminateProcess(IntPtr process, uint exitCode);
}
