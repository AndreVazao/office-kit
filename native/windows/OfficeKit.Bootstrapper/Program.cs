using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using Microsoft.Win32.SafeHandles;

internal static class Program
{
    private const uint ErrorInsufficientBuffer = 122;
    private const uint AppModelErrorNoPackage = 15700;
    private const int InitialSystemDirectoryCapacity = 260;
    private const int MaximumSystemDirectoryCapacity = 32768;
    private const string PrototypePackageName = "AndreVazao.OfficeKit.BootstrapperPrototype";

    private static int Main(string[] args)
    {
        if (args.Length == 1 && string.Equals(args[0], "--protocol-self-test", StringComparison.Ordinal))
            return HandoffFrameProtocol.RunSelfTest();

        if (args.Length > 1 || (args.Length == 1 && !string.Equals(args[0], "--probe", StringComparison.Ordinal)))
        {
            Console.Error.WriteLine("usage: OfficeKit.Bootstrapper [--probe | --protocol-self-test]");
            return 64;
        }

        try
        {
            var systemDirectory = GetSystemDirectoryFromWindows();
            var package = GetCurrentPackageIdentity();
            var processImagePath = GetCurrentProcessImagePath();
            var packageInstallPath = package.Status == "packaged" ? GetCurrentPackagePath() : null;
            var executableWithinPackage = packageInstallPath is not null &&
                IsPathWithinDirectory(processImagePath, packageInstallPath);

            if (package.Status == "packaged")
            {
                if (!package.FullName!.StartsWith(PrototypePackageName + "_", StringComparison.Ordinal))
                    throw new InvalidOperationException("unexpected_package_full_name");
                if (!package.FamilyName!.StartsWith(PrototypePackageName + "_", StringComparison.Ordinal))
                    throw new InvalidOperationException("unexpected_package_family_name");
                if (!executableWithinPackage)
                    throw new InvalidOperationException("process_image_outside_package");
            }

            var packagedNodeChild = package.Status == "packaged"
                ? LaunchPackagedNodeChild(packageInstallPath!, package.FullName!)
                : null;

            var result = new
            {
                ok = true,
                probeOnly = true,
                systemDirectory,
                packageIdentityStatus = package.Status,
                packageFullName = package.FullName,
                packageFamilyName = package.FamilyName,
                packageInstallPath,
                processImagePath,
                executableWithinPackage,
                environmentAuthorityUsed = false,
                processId = Environment.ProcessId,
                packagedNodeChild
            };

            var resultJson = JsonSerializer.Serialize(result);
            if (package.Status == "packaged")
            {
                WritePackageActivationMarker(resultJson, package.FamilyName!);
                // Keep the prototype bootstrapper alive briefly so the CI adversarial
                // lab can test whether a same-user process can spoof it as the parent.
                Thread.Sleep(TimeSpan.FromSeconds(20));
            }

            Console.WriteLine(resultJson);
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine(JsonSerializer.Serialize(new
            {
                ok = false,
                error = error.GetType().Name,
                code = error.Message
            }));
            return 1;
        }
    }

    private static string GetSystemDirectoryFromWindows()
    {
        var capacity = InitialSystemDirectoryCapacity;
        while (capacity <= MaximumSystemDirectoryCapacity)
        {
            var buffer = new StringBuilder(capacity);
            var length = GetSystemDirectoryW(buffer, (uint)buffer.Capacity);
            if (length == 0)
                throw new InvalidOperationException($"get_system_directory_failed:{Marshal.GetLastWin32Error()}");

            if (length < buffer.Capacity)
            {
                var value = buffer.ToString();
                if (string.IsNullOrWhiteSpace(value) || !Path.IsPathFullyQualified(value))
                    throw new InvalidOperationException("system_directory_not_absolute");
                return Path.TrimEndingDirectorySeparator(value);
            }

            capacity = checked((int)length + 1);
        }

        throw new InvalidOperationException("system_directory_path_too_long");
    }

    private static PackageIdentity GetCurrentPackageIdentity()
    {
        uint fullNameLength = 0;
        var fullNameStatus = GetCurrentPackageFullName(ref fullNameLength, null);
        if (fullNameStatus == AppModelErrorNoPackage)
            return new PackageIdentity("not_packaged", null, null);
        if (fullNameStatus != ErrorInsufficientBuffer || fullNameLength == 0)
            throw new InvalidOperationException($"package_identity_query_failed:{fullNameStatus}");

        var fullNameBuffer = new StringBuilder(checked((int)fullNameLength));
        var fullNameResult = GetCurrentPackageFullName(ref fullNameLength, fullNameBuffer);
        if (fullNameResult != 0)
            throw new InvalidOperationException($"package_identity_read_failed:{fullNameResult}");

        uint familyNameLength = 0;
        var familyNameStatus = GetCurrentPackageFamilyName(ref familyNameLength, null);
        if (familyNameStatus != ErrorInsufficientBuffer || familyNameLength == 0)
            throw new InvalidOperationException($"package_family_query_failed:{familyNameStatus}");

        var familyNameBuffer = new StringBuilder(checked((int)familyNameLength));
        var familyNameResult = GetCurrentPackageFamilyName(ref familyNameLength, familyNameBuffer);
        if (familyNameResult != 0)
            throw new InvalidOperationException($"package_family_read_failed:{familyNameResult}");

        var familyName = familyNameBuffer.ToString();
        if (string.IsNullOrWhiteSpace(familyName) || Path.GetFileName(familyName) != familyName)
            throw new InvalidOperationException("package_family_name_invalid");

        return new PackageIdentity("packaged", fullNameBuffer.ToString(), familyName);
    }

    private static string GetCurrentPackagePath()
    {
        uint pathLength = 0;
        var status = GetCurrentPackagePathNative(ref pathLength, null);
        if (status != ErrorInsufficientBuffer || pathLength == 0)
            throw new InvalidOperationException($"package_path_query_failed:{status}");

        var buffer = new StringBuilder(checked((int)pathLength));
        var result = GetCurrentPackagePathNative(ref pathLength, buffer);
        if (result != 0)
            throw new InvalidOperationException($"package_path_read_failed:{result}");

        var path = buffer.ToString();
        if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path))
            throw new InvalidOperationException("package_path_not_absolute");
        return Path.TrimEndingDirectorySeparator(Path.GetFullPath(path));
    }

    private static string GetCurrentProcessImagePath()
    {
        var capacity = InitialSystemDirectoryCapacity;
        while (capacity <= MaximumSystemDirectoryCapacity)
        {
            var buffer = new StringBuilder(capacity);
            var length = GetModuleFileNameW(IntPtr.Zero, buffer, (uint)buffer.Capacity);
            if (length == 0)
                throw new InvalidOperationException($"process_image_path_query_failed:{Marshal.GetLastWin32Error()}");

            if (length < buffer.Capacity)
            {
                var path = buffer.ToString();
                if (string.IsNullOrWhiteSpace(path) || !Path.IsPathFullyQualified(path))
                    throw new InvalidOperationException("process_image_path_not_absolute");
                return Path.GetFullPath(path);
            }

            capacity = checked((int)length * 2);
        }

        throw new InvalidOperationException("process_image_path_too_long");
    }

    private static PackagedNodeChildResult LaunchPackagedNodeChild(
        string packageInstallPath,
        string expectedPackageFullName)
    {
        var nodePath = Path.GetFullPath(Path.Combine(packageInstallPath, "node.exe"));
        if (!File.Exists(nodePath))
            throw new InvalidOperationException("packaged_node_runtime_missing");

        var startup = new StartupInfo
        {
            Cb = (uint)Marshal.SizeOf<StartupInfo>()
        };
        var commandLine = new StringBuilder(
            $"\"{nodePath}\" -e \"setTimeout(() => process.exit(0), 5000)\""
        );

        if (!CreateProcessW(
                nodePath,
                commandLine,
                IntPtr.Zero,
                IntPtr.Zero,
                false,
                CreateNoWindow,
                IntPtr.Zero,
                packageInstallPath,
                ref startup,
                out var processInformation))
        {
            throw new InvalidOperationException(
                $"packaged_node_create_process_failed:{Marshal.GetLastWin32Error()}"
            );
        }

        using var childProcess = new SafeKernelHandle(processInformation.Process);
        using var childThread = new SafeKernelHandle(processInformation.Thread);
        var childCompleted = false;

        try
        {
            // Query the process returned by CreateProcessW through its stable handle.
            // Do not reopen a PID supplied by the child or by its command line.
            var childImagePath = GetProcessImagePath(childProcess);
            var childPackageFullName = GetProcessPackageFullName(childProcess);
            var expectedImagePath = Path.GetFullPath(nodePath);
            var imageMatches = string.Equals(
                Path.GetFullPath(childImagePath),
                expectedImagePath,
                StringComparison.OrdinalIgnoreCase
            );

            if (!imageMatches)
                throw new InvalidOperationException("packaged_node_child_image_mismatch");
            if (!string.Equals(
                    childPackageFullName,
                    expectedPackageFullName,
                    StringComparison.Ordinal
                ))
                throw new InvalidOperationException("packaged_node_child_package_identity_mismatch");

            var waitResult = WaitForSingleObject(childProcess, 15000);
            if (waitResult != WaitObject0)
                throw new InvalidOperationException(
                    $"packaged_node_child_wait_failed:{waitResult}:{Marshal.GetLastWin32Error()}"
                );

            childCompleted = true;
            if (!GetExitCodeProcess(childProcess, out var exitCode))
                throw new InvalidOperationException(
                    $"packaged_node_child_exit_code_failed:{Marshal.GetLastWin32Error()}"
                );
            if (exitCode != 0)
                throw new InvalidOperationException($"packaged_node_child_exit_code:{exitCode}");

            return new PackagedNodeChildResult(
                "packaged",
                childPackageFullName,
                childImagePath,
                imageMatches,
                processInformation.ProcessId,
                exitCode
            );
        }
        finally
        {
            if (!childCompleted)
            {
                _ = TerminateProcess(childProcess, 1);
                _ = WaitForSingleObject(childProcess, 5000);
            }
        }
    }

    private static string GetProcessImagePath(SafeKernelHandle process)
    {
        var capacity = InitialSystemDirectoryCapacity;
        while (capacity <= MaximumSystemDirectoryCapacity)
        {
            var buffer = new StringBuilder(capacity);
            var length = (uint)buffer.Capacity;
            if (QueryFullProcessImageNameW(process, 0, buffer, ref length))
            {
                var value = buffer.ToString();
                if (string.IsNullOrWhiteSpace(value) || !Path.IsPathFullyQualified(value))
                    throw new InvalidOperationException("child_process_image_path_invalid");
                return Path.GetFullPath(value);
            }

            var error = Marshal.GetLastWin32Error();
            if (error != ErrorInsufficientBuffer)
                throw new InvalidOperationException($"child_process_image_query_failed:{error}");
            capacity = checked(capacity * 2);
        }

        throw new InvalidOperationException("child_process_image_path_too_long");
    }

    private static string? GetProcessPackageFullName(SafeKernelHandle process)
    {
        uint length = 0;
        var status = GetPackageFullName(process, ref length, null);
        if (status == AppModelErrorNoPackage)
            return null;
        if (status != ErrorInsufficientBuffer || length == 0)
            throw new InvalidOperationException($"child_package_identity_query_failed:{status}");

        var buffer = new StringBuilder(checked((int)length));
        var result = GetPackageFullName(process, ref length, buffer);
        if (result != 0)
            throw new InvalidOperationException($"child_package_identity_read_failed:{result}");

        var value = buffer.ToString();
        if (string.IsNullOrWhiteSpace(value) || Path.GetFileName(value) != value)
            throw new InvalidOperationException("child_package_full_name_invalid");
        return value;
    }

    private static bool IsPathWithinDirectory(string candidatePath, string directoryPath)
    {
        var candidate = Path.GetFullPath(candidatePath);
        var directory = Path.TrimEndingDirectorySeparator(Path.GetFullPath(directoryPath));
        var prefix = directory + Path.DirectorySeparatorChar;
        return candidate.StartsWith(prefix, StringComparison.OrdinalIgnoreCase);
    }

    private static void WritePackageActivationMarker(string serializedResult, string packageFamilyName)
    {
        var localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        if (string.IsNullOrWhiteSpace(localAppData))
            throw new InvalidOperationException("package_local_app_data_unavailable");

        var localState = Path.Combine(localAppData, "Packages", packageFamilyName, "LocalState");
        Directory.CreateDirectory(localState);

        var markerName = $"bootstrap-probe-{Environment.ProcessId}-{DateTime.UtcNow.Ticks}.json";
        var markerPath = Path.Combine(localState, markerName);
        var payload = Encoding.UTF8.GetBytes(serializedResult);
        using var stream = new FileStream(markerPath, FileMode.CreateNew, FileAccess.Write, FileShare.Read);
        stream.Write(payload);
        stream.Flush(true);
    }

    private sealed record PackageIdentity(string Status, string? FullName, string? FamilyName);

    private sealed record PackagedNodeChildResult(
        string packageIdentityStatus,
        string? packageFullName,
        string processImagePath,
        bool imagePathMatchesExpectedRuntime,
        uint processId,
        uint exitCode
    );

    private const uint CreateNoWindow = 0x08000000;
    private const uint WaitObject0 = 0x00000000;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct StartupInfo
    {
        public uint Cb;
        public IntPtr Reserved;
        public IntPtr Desktop;
        public IntPtr Title;
        public uint X;
        public uint Y;
        public uint XSize;
        public uint YSize;
        public uint XCountChars;
        public uint YCountChars;
        public uint FillAttribute;
        public uint Flags;
        public ushort ShowWindow;
        public ushort Reserved2;
        public IntPtr Reserved2Pointer;
        public IntPtr StdInput;
        public IntPtr StdOutput;
        public IntPtr StdError;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct ProcessInformation
    {
        public IntPtr Process;
        public IntPtr Thread;
        public uint ProcessId;
        public uint ThreadId;
    }

    private sealed class SafeKernelHandle : SafeHandleZeroOrMinusOneIsInvalid
    {
        public SafeKernelHandle(IntPtr handle) : base(true) => SetHandle(handle);
        protected override bool ReleaseHandle() => CloseHandle(handle);
    }

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool CreateProcessW(
        string applicationName,
        StringBuilder commandLine,
        IntPtr processAttributes,
        IntPtr threadAttributes,
        bool inheritHandles,
        uint creationFlags,
        IntPtr environment,
        string currentDirectory,
        ref StartupInfo startupInfo,
        out ProcessInformation processInformation
    );

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern bool QueryFullProcessImageNameW(
        SafeKernelHandle process,
        uint flags,
        StringBuilder imageName,
        ref uint size
    );

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern uint GetPackageFullName(
        SafeKernelHandle process,
        ref uint packageFullNameLength,
        StringBuilder? packageFullName
    );

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern uint WaitForSingleObject(SafeKernelHandle handle, uint milliseconds);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool GetExitCodeProcess(SafeKernelHandle process, out uint exitCode);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool TerminateProcess(SafeKernelHandle process, uint exitCode);

    [DllImport("kernel32.dll", SetLastError = true)]
    private static extern bool CloseHandle(IntPtr handle);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern uint GetSystemDirectoryW(StringBuilder lpBuffer, uint uSize);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern uint GetCurrentPackageFullName(ref uint packageFullNameLength, StringBuilder? packageFullName);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)]
    private static extern uint GetCurrentPackageFamilyName(ref uint packageFamilyNameLength, StringBuilder? packageFamilyName);

    [DllImport("kernel32.dll", EntryPoint = "GetCurrentPackagePath", CharSet = CharSet.Unicode)]
    private static extern uint GetCurrentPackagePathNative(ref uint packagePathLength, StringBuilder? packagePath);

    [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern uint GetModuleFileNameW(IntPtr hModule, StringBuilder lpFilename, uint nSize);
}
