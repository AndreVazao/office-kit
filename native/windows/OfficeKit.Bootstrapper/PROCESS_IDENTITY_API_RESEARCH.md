# Windows process identity API research

Status: research checkpoint only; no production implementation or transport approval.
Reviewed: 2026-12-02.
Related: PR #139; HANDOFF_PROTOCOL.md; issues #104, #110, #140 and #141.

## Purpose

Record the documented Windows API building blocks relevant to a bootstrapper-to-host handoff, and distinguish what each API proves from what it does not prove. This note does not authorize changing the production resolver, launching Node from the diagnostic probe, or treating a candidate handle protocol as authenticated.

## Documented API building blocks

| Requirement | Candidate API | What it provides | What it does not prove |
|---|---|---|---|
| Query a process image | QueryFullProcessImageNameW(hProcess, ...) | Image path for the process represented by a process handle with query rights | Publisher trust, package integrity, or who created the process |
| Query package family | GetPackageFamilyName(hProcess, ...) | Package family identity for the process represented by the handle | Publisher identity or proof of Shell activation |
| Query package full name | GetPackageFullName(hProcess, ...) | Package full name for the process represented by the handle | That the process was started by the intended bootstrapper |
| Bind handle to a process ID | GetProcessId(hProcess) | PID represented by the handle | Stable identity if the design later discards the handle and reopens by PID |
| Bind identity to process lifetime | GetProcessTimes(hProcess, ...) | Creation time for the process represented by the handle | Creator identity or publisher trust |
| Restrict inherited handles | STARTUPINFOEX + PROC_THREAD_ATTRIBUTE_HANDLE_LIST | Explicit list of inheritable handles passed during process creation | Authentication of the process that supplied those handles |
| Create the host | CreateProcessW | Creates the child process; extended startup attributes permit controlled handle inheritance | By itself, a secure parent/child authentication protocol |

Microsoft references:

- [GetPackageFamilyName](https://learn.microsoft.com/windows/win32/api/appmodel/nf-appmodel-getpackagefamilyname)
- [GetPackageFullName](https://learn.microsoft.com/windows/win32/api/appmodel/nf-appmodel-getpackagefullname)
- [QueryFullProcessImageNameW](https://learn.microsoft.com/windows/win32/api/winbase/nf-winbase-queryfullprocessimagenamew)
- [GetProcessId](https://learn.microsoft.com/windows/win32/api/processthreadsapi/nf-processthreadsapi-getprocessid)
- [GetProcessTimes](https://learn.microsoft.com/windows/win32/api/processthreadsapi/nf-processthreadsapi-getprocesstimes)
- [Create processes and handle inheritance](https://learn.microsoft.com/windows/win32/procthread/creating-processes)
- [UpdateProcThreadAttribute / HANDLE_LIST](https://learn.microsoft.com/windows/win32/api/processthreadsapi/nf-processthreadsapi-updateprocthreadattribute)
- [Process security and access rights](https://learn.microsoft.com/windows/win32/procthread/process-security-and-access-rights)

## Important security distinctions

1. A process handle is stronger than a PID because it continues to refer to the same kernel process object for the lifetime of that handle. Keep the handle open while validating; do not reduce it to a PID and reopen it later.
2. Image path and package identity queried from the same handle bind those facts to the process object represented by that handle. They do not prove that the image is signed by the expected publisher or that package integrity enforcement is active. Those remain separate checks.
3. An explicit inherited-handle allowlist reduces ambient handle leakage. It does not authenticate the sender: an arbitrary process can create its own child and pass its own handles.
4. A PID or parent-process identifier is not an authentication token. Windows process creation supports parent-process attribute selection (PROC_THREAD_ATTRIBUTE_PARENT_PROCESS); therefore a reported parent PID must not be treated as proof of the actual creator.
5. A private anonymous pipe is not independently authenticated merely because it is inherited. A process can create its own pipe and pass its own endpoint to a child.
6. A nonce prevents replay only after the channel and peer have been authenticated. Sending a MAC key over an unauthenticated channel does not solve peer authentication.
7. Same-user process access, handle duplication, process injection/debug rights, process lifetime and package activation semantics must be included in the threat model. The API list above does not resolve these questions.

## Candidate prototype sequence — not approved

The next implementation experiment, if the design review accepts it, should be an isolated native Windows test harness and must not be wired to the Office Kit host:

1. Create a test parent process that records its own image, package family/full name, PID and creation time using documented APIs.
2. Create a child using CreateProcessW and STARTUPINFOEX, with PROC_THREAD_ATTRIBUTE_HANDLE_LIST containing only the explicitly required test handles.
3. Pass a real process handle to the parent process and a one-shot private channel handle. Do not pass a PID as the authority.
4. In the child, query the inherited process handle directly with GetProcessId, GetProcessTimes, QueryFullProcessImageNameW, GetPackageFamilyName and GetPackageFullName.
5. Demonstrate that the child can bind the received process handle to the intended launch session and that a forged parent-process attribute, a different process handle, a same-user decoy, handle substitution, process exit and replay all fail closed.
6. Prove that the channel endpoint could not have been substituted or independently created by an untrusted same-user process. If this cannot be proven using documented, supported Windows mechanisms, reject the proposed transport and redesign the entry point.
7. Run the tests on each deliberately supported Windows version, including a disposable VM for adversarial cases. Do not weaken package ACLs, PICE or the developer trust store.

The prototype must separately verify package publisher/signature and the executable's containment in the OS-reported package installation directory. The receiver must not open SQLite, publisher policy, credentials or adapters before all handoff checks pass.

## Decision

The APIs above provide useful primitives, not a complete authentication proof. No claim is made that the creator relationship is solved. In particular, do not implement a PID-only fallback, trust a claimed parent PID, or accept a same-user ACL as the sole peer check.

Until the native adversarial harness proves the complete relationship, the existing diagnostic bootstrapper must continue to exit without launching Node. The production resolver's inherited SystemRoot/WINDIR trust limitation remains open under issue #140. Installer provisioning (#104), commercial Authenticode validation (#110) and protected policy anti-replay (#141) remain independent gates.

## Isolated adversarial lab checkpoint — 2026-11-29

An isolated Windows-only experiment now exists under
`native/windows/OfficeKit.ProcessIdentityLab/`. It is wired into the Windows
CI job but has not yet produced exact-HEAD execution evidence.

- `--parent-spoof-test` creates a disposable same-user decoy process, selects it
  with the documented `PROC_THREAD_ATTRIBUTE_PARENT_PROCESS` attribute, and
  checks the child's reported `InheritedFromUniqueProcessId`. This is intended
  to demonstrate why a reported parent PID is not proof of the actual creator.
  The child-side observation currently uses `NtQueryInformationProcess` for
  test diagnostics only; it is not proposed as a production trust API.
- `--handle-identity-test` duplicates a query-only handle to the current
  process and compares `GetProcessId` and `GetProcessTimes` through both
  handles. This tests stable identity of a live duplicated handle, not the
  provenance of a handle received over IPC.

The lab does not yet test arbitrary handle substitution, malicious handle
duplication into another process, pipe/anonymous-channel impersonation or
same-user IPC squatting. Those remain open. A passing run will demonstrate
specific threat properties only and will not authenticate a bootstrapper or
authorize Node launch. CI execution on the exact current PR HEAD is still
required before reporting either experiment as passed.


## Expanded handle substitution checkpoint — 2026-12-01

The isolated lab now includes `--handle-substitution-test`. It starts a disposable same-user decoy process, opens a query-only process handle to that decoy, and compares the handle's `GetProcessId` and `GetProcessTimes` values against the independently selected current-process identity. The test passes only when the valid handle is shown to identify a different process object.

This is a negative demonstration of why “a valid process handle was received” is not enough. It does **not** simulate an IPC-received handle, prove who supplied it, test cross-process handle duplication, or authenticate a same-user channel. The Windows CI invokes this case alongside the existing parent-PID spoof and duplicated-handle identity tests. Exact-HEAD Windows results are required before treating the new case as validated.


## Exact-head adversarial-lab evidence — 2026-12-02

PR #139 code/test HEAD `273ff9ce6f3217d6a52d013d048c840794e6b9b7` passed CI [#46891156096](https://github.com/AndreVazao/office-kit/actions/runs/46891156096) and visual [#46891156330](https://github.com/AndreVazao/office-kit/actions/runs/46891156330) on the same SHA. Both Windows Node 22 and Node 26.13.1 jobs passed:

- `parent_process_attribute_spoof`: the child-reported inherited parent PID matched the selected decoy, not the actual creator.
- `duplicated_process_handle_identity`: original and duplicated live handles returned the same PID and creation time.
- `substituted_process_handle_identity`: a valid same-user handle to a decoy identified a different process object from the expected process.

The harness is a negative demonstration, not an authenticated handoff. It does not test a real IPC-received handle, malicious cross-process handle duplication, same-user pipe impersonation or channel squatting. Cleanup now places decoy-handle acquisition inside the cleanup scope and waits for child/decoy termination. These hosted-runner results do not replace disposable VM adversarial testing on each supported Windows build.


## 2026-12-15 — MSIX direct-launch boundary experiment and browser timing hardening

- Added `--direct-package-node-launch` to `OfficeKit.ProcessIdentityLab` and wired it into the MSIX package-activation test. The lab runs as an un-packaged same-user process and attempts `CreateProcessW` directly against the installed package-local `node.exe`. The child payload is a fixed inert timer; it does not start the Office Kit host.
- Observed on Windows Node 22 and 26.13.1: direct creation was denied with Win32 `ERROR_ACCESS_DENIED (5)`; the test records `directLaunchAllowed=false` and `packageIdentityStatus=not_started`. In the same CI job, Shell activation of the MSIX bootstrapper successfully launched package-local Node; the parent queried the exact child process handle and verified the expected package image path and package full name, then observed exit code 0.
- This is evidence that the tested MSIX/PICE package boundary blocks an un-packaged same-user process from directly creating its packaged Node runtime, while the declared Shell activation route works. It strengthens the prototype's OS activation boundary. It is not proof of a production host launcher, authenticated IPC, runtime tamper blocking across every install mode, commercial publisher trust, or physical-device acceptance.
- The Avatar Studio external GLB playback acceptance was also hardened: removed the fixed 650 ms sleep and now polls actual timeline advancement every 100 ms with a bounded 5-second timeout and diagnostics (selected clip, timeline state, clip time, play label and player status). This addresses repeated timing-sensitive failures seen on main and PR branch while preserving the requirement that every clip actually advances.
- Exact PR #139 HEAD `bfe17a912bdc84dd0ec234a311a676b887f00b78`: CI [#49558897631](https://github.com/AndreVazao/office-kit/actions/runs/49558897631) passed all five jobs (Ubuntu/Windows Node 22/26 and Avatar Studio browser acceptance); visual regression [#49558898173](https://github.com/AndreVazao/office-kit/actions/runs/49558898173) passed. The direct-launch result was independently read from both Windows job logs and was identical for Node 22 and Node 26.13.1.
- Current main remains `eb8e091b99480cf223824f4e0e14e2a089223e9a`. PR #139 remains Draft and unmerged. The branch was 190 commits ahead and 0 behind main at this checkpoint.
- Production gates remain: #104 installer/update/recovery, #110 commercial publisher trust/provisioning, #140 System32 provenance and production launcher/handoff, #141 protected anti-replay high-water mark/TPM NV. The production resolver still derives SystemRoot/WINDIR from inherited environment; the GetSystemDirectoryW probe and MSIX experiment are not yet a production trust root or authenticated host channel. Do not mark production-ready.
- Universal remains backend-neutral; DGM-MAT and VST editions remain isolated. No VST/DGM-MAT backend repositories, credentials, trust stores or main-branch settings were changed.
