# Office Kit Windows process identity lab

Status: isolated adversarial demonstration; not a production authentication library.
Target: disposable Windows CI runners and disposable Windows VMs only.

## Purpose

This project demonstrates three Windows process-identity facts that must be reflected
in the bootstrap design:

1. `PROC_THREAD_ATTRIBUTE_PARENT_PROCESS` allows a creator to select a different
   process as the child process's reported parent. The child reads
   `InheritedFromUniqueProcessId` through `NtQueryInformationProcess` and the
   test requires it to match the selected decoy process, not the actual creator.
2. A duplicated live process handle continues to identify the same process object:
   `GetProcessId` and `GetProcessTimes` are compared through both handles.
3. A separately opened, valid same-user process handle can identify a different process
   object; the receiver must compare the live handle identity with independently
   established expectations rather than accepting an arbitrary valid handle.

Run on Windows with .NET 8:

    dotnet run --project native/windows/OfficeKit.ProcessIdentityLab/OfficeKit.ProcessIdentityLab.csproj --configuration Release -- --parent-spoof-test
    dotnet run --project native/windows/OfficeKit.ProcessIdentityLab/OfficeKit.ProcessIdentityLab.csproj --configuration Release -- --handle-identity-test
    dotnet run --project native/windows/OfficeKit.ProcessIdentityLab/OfficeKit.ProcessIdentityLab.csproj --configuration Release -- --handle-substitution-test

The parent-spoof test starts a disposable same-user decoy process and creates a
second child with the decoy selected via the documented process-thread attribute.
The test writes its result to a unique temporary file and removes it afterward.
The handle test duplicates a query-only handle to the current process and compares
the PID and creation time returned through both handles. The substitution test starts
a disposable same-user decoy, opens a query-only handle to it, and proves its PID and
creation time differ from the expected current-process identity.

## Security interpretation

A passing parent-spoof test is a negative security result: it demonstrates that
the child-reported parent PID is not proof of the actual creator. It does not
authenticate a bootstrapper or approve an IPC transport.

A passing duplicated-handle test demonstrates stable object identity while the
handle remains open. It does not prove that a received handle was supplied by a
trusted bootstrapper, nor does it defeat a malicious same-user process that can
create its own child and its own channel.

The substitution case proves only that a valid handle can identify the wrong process object if the receiver accepts an untrusted handle. It does not test a real IPC-received handle, malicious handle duplication into another process, process injection/debug privileges, pipe squatting, same-user channel impersonation, package publisher trust, MSIX PICE runtime remediation, or actual bootstrapper-to-host IPC. Those remain explicit security gates. No result from this lab authorizes Node launch.

## Isolation and safety

- No production Office Kit host or backend is started.
- No DGM-MAT or VST repository or adapter is modified.
- No credentials, SQLite databases, publisher policy or package ACLs are opened.
- The lab uses only a short-lived child process and a temporary result file.
- Run only on Windows test machines; it is not a supported production component.

The next design review must determine whether documented Windows APIs can
authenticate the actual creator and constrain a same-user channel. If that cannot
be proved, reject this handoff design and select a different trusted entry point.


## Exact-head validation and cleanup — 2026-12-02

Both Windows Node 22 and Node 26.13.1 CI jobs passed all three demonstrations on PR #139 code/test HEAD `273ff9ce6f3217d6a52d013d048c840794e6b9b7` (CI [#46891156096](https://github.com/AndreVazao/office-kit/actions/runs/46891156096); visual [#46891156330](https://github.com/AndreVazao/office-kit/actions/runs/46891156330)). The logs show the selected parent PID differs from the actual creator, duplicated handles preserve the same process identity, and a valid handle can identify a different process object.

Cleanup was hardened: parent-spoof decoy-handle acquisition is inside the `try/finally` scope; a timed-out child is terminated and awaited; decoy processes are awaited after termination. Forced cleanup-failure injection has not been separately tested. The lab remains a negative demonstration, not an IPC or creator-authentication implementation.
