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


## 2026-12-15 — MSIX direct-launch boundary experiment and browser timing hardening

- Added `--direct-package-node-launch` to `OfficeKit.ProcessIdentityLab` and wired it into the MSIX package-activation test. The lab runs as an un-packaged same-user process and attempts `CreateProcessW` directly against the installed package-local `node.exe`. The child payload is a fixed inert timer; it does not start the Office Kit host.
- Observed on Windows Node 22 and 26.13.1: direct creation was denied with Win32 `ERROR_ACCESS_DENIED (5)`; the test records `directLaunchAllowed=false` and `packageIdentityStatus=not_started`. In the same CI job, Shell activation of the MSIX bootstrapper successfully launched package-local Node; the parent queried the exact child process handle and verified the expected package image path and package full name, then observed exit code 0.
- This is evidence that the tested MSIX/PICE package boundary blocks an un-packaged same-user process from directly creating its packaged Node runtime, while the declared Shell activation route works. It strengthens the prototype's OS activation boundary. It is not proof of a production host launcher, authenticated IPC, runtime tamper blocking across every install mode, commercial publisher trust, or physical-device acceptance.
- The Avatar Studio external GLB playback acceptance was also hardened: removed the fixed 650 ms sleep and now polls actual timeline advancement every 100 ms with a bounded 5-second timeout and diagnostics (selected clip, timeline state, clip time, play label and player status). This addresses repeated timing-sensitive failures seen on main and PR branch while preserving the requirement that every clip actually advances.
- Exact PR #139 HEAD `bfe17a912bdc84dd0ec234a311a676b887f00b78`: CI [#49558897631](https://github.com/AndreVazao/office-kit/actions/runs/49558897631) passed all five jobs (Ubuntu/Windows Node 22/26 and Avatar Studio browser acceptance); visual regression [#49558898173](https://github.com/AndreVazao/office-kit/actions/runs/49558898173) passed. The direct-launch result was independently read from both Windows job logs and was identical for Node 22 and Node 26.13.1.
- Current main remains `eb8e091b99480cf223824f4e0e14e2a089223e9a`. PR #139 remains Draft and unmerged. The branch was 190 commits ahead and 0 behind main at this checkpoint.
- Production gates remain: #104 installer/update/recovery, #110 commercial publisher trust/provisioning, #140 System32 provenance and production launcher/handoff, #141 protected anti-replay high-water mark/TPM NV. The production resolver still derives SystemRoot/WINDIR from inherited environment; the GetSystemDirectoryW probe and MSIX experiment are not yet a production trust root or authenticated host channel. Do not mark production-ready.
- Universal remains backend-neutral; DGM-MAT and VST editions remain isolated. No VST/DGM-MAT backend repositories, credentials, trust stores or main-branch settings were changed.


## 2026-12-25 — selected packaged-parent launch boundary test

The MSIX activation workflow now keeps the prototype bootstrapper alive for a bounded
20-second diagnostic window after writing its activation marker. During that window,
the un-packaged same-user process-identity lab:

1. Opens the reported bootstrapper PID with process-create, query and synchronize rights.
2. Independently checks the live handle's executable image, package family and full
   package name against the installed package.
3. Requires the selected bootstrapper process to remain alive.
4. Uses that verified live handle as `PROC_THREAD_ATTRIBUTE_PARENT_PROCESS` while
   attempting to create the package-local Node runtime with a fixed inert timer.
5. Requires Windows to reject process creation with `ERROR_ACCESS_DENIED (5)`.

Any successful process creation, unexpected Win32 error, unavailable process handle,
identity mismatch or expired bootstrapper window fails the test. The test does not
use the reported parent PID as proof: it opens and checks the live process object
before passing that handle to `CreateProcessW`.

This is a focused adversarial test of a potential PICE parent-attribute bypass. It
does not authenticate production IPC, prove System32 provenance in the Node host,
or establish that the normal launcher works without installer provisioning. Both
Windows Node matrix jobs execute the test through the signed disposable MSIX
activation workflow. No Office Kit host, backend, credentials or Avatar Studio
code is launched or modified by this test.
