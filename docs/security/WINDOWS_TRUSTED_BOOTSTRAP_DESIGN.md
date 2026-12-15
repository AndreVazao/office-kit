# Windows trusted bootstrap and host-process boundary

Status: signed MSIX install/activation prototype tested on disposable Windows CI runners; trusted production bootstrap and authenticated host handoff not implemented.  
Related: #104, #110, #140, #141, PR #139.  
Last reviewed: 2026-12-02.

## Exact-head security-lab checkpoint — 2026-12-02

PR #139 code/test HEAD `273ff9ce6f3217d6a52d013d048c840794e6b9b7` passed CI [#46891156096](https://github.com/AndreVazao/office-kit/actions/runs/46891156096) and visual [#46891156330](https://github.com/AndreVazao/office-kit/actions/runs/46891156330) on the same SHA. Both Windows jobs passed the 17-case frame parser, parent-process-attribute spoof, duplicated-handle identity and substituted-handle demonstrations.

The parser self-test labels the sequence rejection accurately as a non-zero initial sequence and emits `replayProtectionImplemented=false`. It validates format only; an identical valid frame remains acceptable on repeated calls. No sender, creator, channel or session replay authentication is implemented.

The process lab cleanup was hardened so failure to open the decoy handle still enters the cleanup scope, a timed-out child is terminated and awaited, and the decoy process is awaited after termination. These tests run only on disposable GitHub-hosted Windows runners.

The MSIX job reports `processTrustLabelAceVerified=true`, `runtimeTamperBlockingVerified=false` and `productionPublisherTrustVerified=false`. The package uses an ephemeral self-signed development certificate. The executable remains probe-only and does not launch Node. The production resolver still trusts inherited SystemRoot/WINDIR (#140); the default anti-replay anchor remains unsupported (#141). No commercial publisher trust, full installer lifecycle or physical-PC acceptance is established.

## Decision summary

Do not treat inherited `SystemRoot` or `WINDIR` as provenance. The current `windows-system-executable.mjs` checks syntax and consistency, but an attacker-controlled parent can supply two matching values that point to a decoy Windows tree. Absolute paths and a sanitized child `PATH` reduce search-order attacks; they do not authenticate the root.

A signed MSIX package with Package Integrity Enforcement (PICE) is a viable candidate for protecting packaged executable content and establishing a Windows-managed package identity. It is not, by itself, proof that a Node child was started through the intended bootstrapper, nor does it authenticate arbitrary environment variables or IPC messages. The implementation must prove the full activation and child-process chain on supported Windows versions.

Microsoft references:

- [Enforce Package Integrity Check](https://learn.microsoft.com/en-us/windows/msix/desktop/tamper-protection)
- [Sign an MSIX package — Package Integrity Enforcement](https://learn.microsoft.com/en-us/windows/msix/package/signing-package-overview)
- [uap10:PackageIntegrity](https://learn.microsoft.com/en-us/uwp/schemas/appxpackage/uapmanifestschema/element-uap10-packageintegrity)
- [uap10:Content](https://learn.microsoft.com/en-us/uwp/schemas/appxpackage/uapmanifestschema/element-uap10-content)
- [MSIX on Windows 10 and Windows 11](https://learn.microsoft.com/en-us/windows/apps/package-and-deploy/msix-windows10-windows11)
- [GetSystemDirectoryW](https://learn.microsoft.com/en-us/windows/win32/api/sysinfoapi/nf-sysinfoapi-getsystemdirectoryw)

## Security properties and non-properties

PICE is expected to make Windows validate the package's signed block map and package contents at deployment/runtime, and block launch with remediation when package files are detected as tampered. The manifest must explicitly include `uap10:PackageIntegrity` with `uap10:Content Enforcement="on"`; merely declaring the parent element is insufficient.

PICE does **not** establish any of the following by itself:

- that an environment variable was written by the bootstrapper;
- that a process was launched by the intended parent rather than directly by a user or another process;
- that a named-pipe client is the intended child;
- that a user-writable policy file is fresh rather than replayed;
- that the publisher certificate is trusted by every target machine;
- that a package feature is supported on every Windows SKU/build in the commercial support matrix.

The package's signed identity and runtime process identity must be checked using documented Windows APIs in the prototype. The package identity inherited by a full-trust child must be verified rather than assumed.

## Preferred architecture to prototype

1. **Signed package boundary.** Package the native bootstrapper, Node runtime, host modules and native helper inside one signed MSIX. Enable PICE in the package manifest. Do not place executable dependencies in a mutable external directory.
2. **OS activation boundary.** Declare the native bootstrapper as the package's full-trust desktop entry point and test activation through the Windows package activation mechanism. The bootstrapper calls `GetSystemDirectoryW` directly; it never derives System32 from `SystemRoot`, `WINDIR`, `PATH`, current directory or caller-supplied arguments.
3. **Constrained child launch.** The bootstrapper launches the packaged Node runtime by a verified package-relative absolute path. Do not pass the system directory as an authority-bearing environment variable. Environment is configuration, not trust.
4. **No generic system-command launcher.** Remove production dependencies on `powershell.exe`, `whoami.exe` and `icacls.exe` where practical. Replace SID lookup with `GetTokenInformation(TokenUser)`, ACL changes with native security-descriptor/ACL APIs, CNG operations with NCrypt APIs, and signature checks with the native WinTrust helper. Keep the helper's executable and all code inside the PICE-protected package. If a system executable remains necessary, it must be invoked only through a separately reviewed native broker that obtains its path from `GetSystemDirectoryW` and accepts a fixed operation enum, never an arbitrary path or command.
5. **Authenticated host handoff.** Prefer a private inherited IPC channel created by the bootstrapper with an explicit handle-inheritance allowlist. The host must validate the channel type, protocol version, operation allowlist, message size, nonce/sequence and peer process/package identity. Do not authenticate the channel solely with a pipe name, PID, command-line value or environment variable. If peer identity cannot be proven, startup fails closed.
6. **Policy and anti-replay remain separate.** Publisher policy must remain bound to installation ID and edition and be verified by native WinTrust/CNG. The monotonic anti-replay anchor in #141 must live outside the user-writable profile and have crash-safe update/recovery semantics. MSIX PICE does not replace this control.

The native broker option is not approved until its peer-authentication and handle-inheritance design is proven against direct-launch, handle-substitution, pipe-squatting, PID-reuse and same-user process attacks. If those properties cannot be established reliably, eliminate the broker and implement the required OS operations in the native package entry point itself.

## Why the current resolver is not a mitigation closure

`resolveWindowsSystemRoot()` currently accepts inherited `SystemRoot` or `WINDIR`, checks absolute drive paths and rejects inconsistent pairs. A hostile parent can set both values consistently to a decoy directory. `createWindowsSystemProcessOptions()` then places that derived directory in child environment and working directory. Sanitizing `PATH` does not fix forged provenance.

The current production host uses these system executables for publisher-policy key reading, user SID lookup, ACL application and WinTrust helper invocation. Each call site must be removed or moved behind a trusted native boundary before #140 can close. Tests must prove that decoy executables in CWD and PATH are never executed and that forged environment values cannot influence any privileged path.

## Required prototype layout

The first implementation slice should be isolated under `tools/windows/msix-prototype/` and `native/windows/OfficeKit.Bootstrapper/`, with no change to the existing production launcher until the prototype has passed its tests.

Required artifacts:

- MSIX manifest with explicit full-trust desktop entry point and PICE enforcement.
- Minimal native bootstrapper that reports package identity, obtains System32 via `GetSystemDirectoryW`, launches only the package-relative Node executable, and records the child process identity.
- A native test probe that reports package identity, executable image path, parent PID, current directory and selected environment fields without executing system commands.
- A tamper test that modifies a staged package file and demonstrates Windows blocks activation or triggers documented remediation.
- A direct-launch test proving that bypassing the declared package entry point is rejected by the host.
- A forged-`SystemRoot`/`WINDIR` test proving those values have no authority.
- A decoy `powershell.exe`, `whoami.exe` and `icacls.exe` test in both CWD and PATH.
- IPC tests for missing, malformed, replayed, oversized and wrong-peer messages.
- A physical Windows 11 acceptance run and a separately supported Windows 10 SKU/build run if Windows 10 remains in the support policy.

No production code should be changed by the prototype until these tests demonstrate the claimed properties.

## Platform support decision

Microsoft's current MSIX feature matrix states that PICE for non-Store packages requires Windows 10 version 2004/build 19041 or later and is available on Windows 11. The same matrix states that Windows 10 non-LTSC mainstream support ended on 2025-10-14, and that MSIX Persistent Identity is Windows 11-only. Therefore:

- Windows 10 build 19045 compatibility is not a sufficient commercial support commitment.
- Do not depend on MSIX Persistent Identity for Windows 10.
- Define a supported Windows 11 baseline for commercial distribution unless a specific supported Windows 10 LTSC/ESU target is deliberately selected.
- Treat the user's Windows 10 Home PC as a development/compatibility target only until its support and security-update status is confirmed.

## Acceptance gates

| Gate | Required evidence | Failure behavior |
|---|---|---|
| Package signature | Trusted publisher chain and signed manifest/block map | Reject install/activation |
| PICE | Runtime tamper detection on each supported OS | Reject launch; allow Windows repair flow |
| Entry-point activation | Windows launches the declared bootstrapper | Reject direct/unverified launch |
| Package identity | Bootstrapper and host report expected package family/full name | Fail closed |
| System directory | Bootstrapper calls `GetSystemDirectoryW`; no inherited-root dependency | Fail closed |
| Child process | Node image is within the expected package and identity is verified | Fail closed |
| System operations | No untrusted search path or arbitrary command/path input | Fail closed |
| IPC | Peer identity, handle/channel and protocol all validated | Fail closed |
| Publisher policy | Installation/edition binding, native signature verification and ACLs | Fail closed |
| Anti-replay | Protected monotonic anchor and crash/restore tests | Fail closed |
| Lifecycle | Install/update/repair/rollback/uninstall and identity/data retention tested | Do not release |

## Prototype checkpoint — 2026-11-26

An isolated .NET 8 Windows probe now exists under `native/windows/OfficeKit.Bootstrapper/`. It calls `GetSystemDirectoryW` directly and queries `GetCurrentPackageFullName`; it does not read inherited `SystemRoot`/`WINDIR` as the system-directory source. The Windows CI workflow builds and runs it twice, including with both variables forged to the same decoy root, and compares the OS API result. The ordinary GitHub-hosted runner is expected to report `not_packaged`.

This is deliberately a diagnostic probe, not the declared MSIX entry point. It does not launch Node, authenticate a parent or child, establish package activation, verify PICE/tamper blocking, or provide an IPC handoff. Passing this probe cannot close #104 or #140. The next step is a signed package manifest and activation experiment, not wiring this executable into production.

## Explicit non-claims

This document is a design proposal, not an implementation, test report, installer decision or release approval. No Windows trust boundary is considered closed by documentation alone. PR #139 remains Draft; issues #104, #110, #140 and #141 remain open until their respective implementation and validation evidence exists.


## Exact-head probe validation — 2026-11-26 14:06 UTC

The isolated .NET 8 probe at `native/windows/OfficeKit.Bootstrapper/` passed the normal and forged-matching-environment checks on the code checkpoint `26dcb98a2abbe2143615dd2182e4e71ea9903eb1`. CI [#45834056733](https://github.com/AndreVazao/office-kit/actions/runs/45834056733) passed all four Linux/Windows Node 22/26.13.1 jobs; visual regression [#45834056699](https://github.com/AndreVazao/office-kit/actions/runs/45834056699) passed on that exact SHA. A subsequent documentation-only commit changes the PR head and must be validated independently.

The probe obtains System32 through `GetSystemDirectoryW` and package identity through `GetCurrentPackageFullName`. It does not activate from a signed MSIX, enforce Package Integrity Enforcement, launch Node, authenticate a parent/child handoff or provide an IPC protocol. The production `windows-system-executable.mjs` resolver still derives its root from inherited `SystemRoot`/`WINDIR`; issue #140 remains open. The publisher-policy anti-replay anchor in #141 also remains unsupported. Do not treat this probe as a production bootstrapper or binary-planting fix.

The Windows Node 22 test timeout on the preceding PR head was investigated and corrected; the native WinTrust test remains enabled and passed in a dedicated Windows CI step on `26dcb98`. These results are runner-level evidence only, not physical-PC or commercial-package acceptance.


## 2026-11-27 — unsigned MSIX structural prototype and CI correction

PR #139 added an isolated MSIX packaging experiment under tools/windows/msix-prototype/. On the code checkpoint 2ead8f6a544303e5525bacbe37db5c4a23c38bf5, CI [#46008048821](https://github.com/AndreVazao/office-kit/actions/runs/46008048821) passed all four Ubuntu/Windows Node 22/26.13.1 jobs and visual regression [#46008048810](https://github.com/AndreVazao/office-kit/actions/runs/46008048810) passed on the same SHA. Both Windows jobs built the .NET probe, ran the forged-SystemRoot/WINDIR check, built and unpacked the unsigned MSIX, inspected the manifest/block map/executable, and completed the existing CNG/WinTrust and three portable edition bundle tests.

The MSIX output is deliberately unsigned and uses a development-only publisher. The bootstrapper executable is still a diagnostic probe: it reports GetSystemDirectoryW and package identity, then exits. It does not launch Node, authenticate a parent/child handoff, install/activate the package, demonstrate runtime PICE tamper blocking, or implement upgrade/rollback/repair/uninstall. Issues #104, #110, #140 and #141 remain open. No installer or production readiness is claimed.

The preceding exact head 868769e291613ac12c02c724779943ae11c946e8 had a real test failure: windows-service-inspection.test.mjs still expected 60 seconds to be rejected after the implementation raised its maximum to 90 seconds to accommodate the 60-second CIM operation timeout plus process overhead. The test was corrected on 2ead8f6 to reject values below 250 ms and above 90 seconds, and to accept/assert the 90-second upper boundary. No failing test was skipped or suppressed.

The MSIX prototype build is being hardened to refuse filesystem roots, the repository root, output paths containing the repository, reparse-point output directories and non-empty output directories. It no longer recursively deletes a caller-supplied output path. New Windows CI tests verify that a sentinel file in a non-empty output directory remains unchanged. This additional guard is awaiting validation on the next exact PR head.

## 2026-11-28 — signed MSIX activation experiment

The isolated bootstrap probe now reports both package full name and package family name. When Windows gives the process package identity, it writes a uniquely named diagnostic marker under the package's LocalState directory. The CI integration creates a short-lived self-signed code-signing certificate matching the prototype manifest publisher, imports the public certificate into the disposable runner's Local Machine Trusted People store, signs the MSIX, installs it with Add-AppxPackage, activates the app through the Windows Shell AppsFolder identity, verifies the package identity and GetSystemDirectoryW result, checks the installed manifest's Package Integrity Enforcement declaration, uninstalls the package and removes the temporary certificate.

Code checkpoint dc8c202e89db51be93fe51b319bcd60c6d92bbc8 passed CI run 46150519236 on all four Ubuntu/Windows Node 22/26.13.1 jobs. The signed install/activation step passed on both Windows jobs. Visual regression 46150519209 passed on the same SHA.

This is a meaningful OS package activation test, but it does not close the trusted-bootstrap design:
- the signing certificate is ephemeral and self-signed, not a production publisher;
- PICE is declared and inspected, but runtime tamper blocking/remediation is not exercised;
- the probe does not launch Node or the Office Kit host;
- no authenticated parent/child relationship or IPC handoff exists;
- no installation CNG publisher-policy key or signed policy is provisioned;
- no upgrade, rollback, repair, retained-data or full uninstall recovery is tested;
- no physical-PC acceptance has been performed.

Do not infer production publisher trust or a trusted host handoff from package identity alone. The SystemRoot resolver remains environment-derived until a production launcher/package boundary and authenticated handoff are implemented and adversarially tested. The later README and canonical documentation commits require their own exact-head CI and visual checks; the dc8c202 results must not be carried forward to those SHAs.


## Exact-head evidence refresh — 2026-11-29

Code/test evidence checkpoint (before this documentation-only refresh): `99535de77c77356bcb1b92c54bc90ea2b67b079a`. The six documentation updates below are later commits and require fresh exact-head CI and visual validation.

- Office Kit CI [#46156068893](https://github.com/AndreVazao/office-kit/actions/runs/46156068893): all four Ubuntu/Windows Node 22/26.13.1 matrix jobs passed. Both Windows jobs passed the MSIX output-directory safety checks, unsigned package build/unpack, ephemeral-certificate package signing/install/Shell activation, installed PICE process-trust-label inspection, write-handle denial check, native WinTrust/CNG tests and the Universal/DGM-MAT/VST portable bundle E2E tests.
- Visual regression [#46156068879](https://github.com/AndreVazao/office-kit/actions/runs/46156068879): passed on the same exact HEAD.
- The installed-package test reports `processTrustLabelAceVerified=true` and `packageExecutableWriteAccessDenied=true`. It deliberately reports `runtimeTamperBlockingVerified=false`: no offline/privileged package modification or Windows repair/remediation was simulated.
- The MSIX entry point remains a diagnostic probe. It does not launch Node, authenticate a host process, or establish parent/child IPC. The production SystemRoot resolver still consumes inherited SystemRoot/WINDIR; a matching forged pair can still select a decoy root. Issue #140 remains open.
- No protected monotonic publisher-policy high-water mark exists; the default anchor remains unsupported/fail-closed. Issue #141 remains open.

These checks apply only to this exact GitHub-hosted CI HEAD. They do not establish commercial publisher trust, physical-PC acceptance, production installer/update/repair/uninstall, runtime PICE tamper remediation, authenticated host handoff, or anti-replay. Keep PR #139 Draft and do not merge on this evidence alone.
## 2026-11-29 — real MSIX activation test failure and correction

The documentation-updated checkpoint `15a6864f241140f5e0fbde6e73438b6af30ddc79` exposed a real Windows Node 26.13.1 failure in the signed MSIX activation integration step. CI [#46269700260](https://github.com/AndreVazao/office-kit/actions/runs/46269700260) failed only in the Windows Node 26.13.1 job; Ubuntu Node 22/26 and Windows Node 22 passed. Visual regression [#46269700240](https://github.com/AndreVazao/office-kit/actions/runs/46269700240) passed on the same failing code/documentation HEAD.

The failing PowerShell assertion reported that the activation marker object had no `ok` property. The test did not treat the marker as valid and the workflow remained red. The correction on code checkpoint `5acd9586d0329d030edf5c100f7d0795f1f5ef39` serializes the diagnostic result once while its compile-time anonymous type is available, writes that exact UTF-8 JSON string to both stdout and the package LocalState marker, and validates that the marker is a non-empty JSON object with the required `ok` and `probeOnly` fields before reading it. This preserves the integration assertion; it does not skip, fake or weaken it.

Fresh CI and visual regression are required on the documentation-updated head created after this correction. The runs associated with `5acd958` are separate from the earlier failed run and must not be conflated. The MSIX experiment remains test-only: ephemeral self-signed publisher, hosted Windows runners, no Node launch, no authenticated IPC, no commercial trust, no privileged/runtime tamper-remediation proof and no physical-PC acceptance. Issues #104, #110, #140 and #141 remain open. PR #139 stays Draft.


## 2026-11-29 — authenticated bootstrap-to-host handoff contract

Added `native/windows/OfficeKit.Bootstrapper/HANDOFF_PROTOCOL.md` as the detailed protocol/security contract. The design explicitly rejects a predictable named pipe, PID-only claims, caller-controlled environment/command-line identity, and a MAC key delivered over the same unauthenticated channel. A private inherited anonymous pipe is only a transport candidate; it is not itself an authenticator. The receiving host must independently verify the actual creating process, stable process handle, executable image and package family identity using a reviewed Windows API path before trusting any frame.

The first frame is bounded to 16 KiB, versioned, one-shot, bound to installation ID and one explicit edition, and contains no arbitrary arguments or environment overrides. The host must reject malformed, replayed, duplicated, oversized or unverified state before opening SQLite, CNG publisher policy, credentials or adapters.

This is a design decision and adversarial acceptance contract, not an implementation. No process handoff or IPC is wired into the probe or production host. If a documented, supported Windows API cannot establish the true creator relationship without a PID-only fallback, the transport design must be rejected rather than weakened. Issue #140 remains open.


## 2026-11-29 — documented process identity API inventory

The companion research note `native/windows/OfficeKit.Bootstrapper/PROCESS_IDENTITY_API_RESEARCH.md` inventories Windows APIs for querying image/package identity and process lifetime through a process handle, plus explicit inherited-handle allowlisting. It distinguishes those primitives from proof of the actual creator relationship. In particular, PID/parent-process attributes, an inherited pipe, a nonce or a same-user ACL do not independently authenticate the peer.

This is not a transport approval or implementation. No process handoff or IPC is wired into the probe or production host. The next gate is an isolated native adversarial harness; if supported Windows APIs cannot establish the complete creator relationship, reject the proposed transport rather than weakening the checks. Issue #140 remains open.


## 2026-12-01 — signed MSIX activation and process-identity lab checkpoint

The exact code/test HEAD before this documentation refresh was `d161d80273787470d3e7a108e90e3325398745fb`. CI [#46456959661](https://github.com/AndreVazao/office-kit/actions/runs/46456959661) passed all four Linux/Windows Node 22/26.13.1 jobs, and visual regression [#46456959708](https://github.com/AndreVazao/office-kit/actions/runs/46456959708) passed on the same SHA.

Both Windows jobs completed the MSIX activation test. The build step emits an unsigned package; the separate activation test creates an ephemeral self-signed certificate, imports its public certificate into the disposable runner's Local Machine Trusted People store, signs the package, installs it with Add-AppxPackage, activates the AppsFolder application through Windows Shell, verifies package full/family identity, install path, process image path and GetSystemDirectoryW output, inspects the installed PICE declaration and Process Trust Label ACE, verifies that the ordinary CI process cannot obtain a write handle to the protected bootstrapper executable, then removes the package and temporary certificate.

The test explicitly reports `runtimeTamperBlockingVerified=false` and `productionPublisherTrustVerified=false`. It does not modify a protected package file offline/with privilege, observe Windows hash-tamper blocking or exercise repair/remediation. The certificate is ephemeral and self-signed; this is not commercial publisher trust or a clean-target deployment test. The probe remains diagnostic-only and does not launch Node or implement parent/child IPC.

The isolated `OfficeKit.ProcessIdentityLab` passes two adversarial demonstrations: a selected parent-process attribute can change the child-reported inherited parent PID, and a duplicated live process handle continues to identify the same process object. These results explain why PID/parent attributes are not creator authentication. They do not prove an authenticated bootstrapper-to-host relationship or approve an IPC transport.

The production `windows-system-executable.mjs` still derives its root from inherited `SystemRoot`/`WINDIR`; matching forged values can select a decoy root. Issue #140 remains open. The default monotonic anchor provider is unsupported and no protected policy-version/hash high-water mark is present; issue #141 remains open. No Node launch, authenticated IPC, commercial publisher trust, physical-PC acceptance, full installer lifecycle or anti-replay guarantee is claimed. PR #139 remains Draft.


## 2026-12-14 — packaged Node child identity experiment

The isolated MSIX bootstrap probe now launches the package-local `node.exe` using `CreateProcessW` with an absolute `lpApplicationName` and package install directory as the working directory. It queries the exact process object returned in `PROCESS_INFORMATION.hProcess` with `QueryFullProcessImageNameW` and `GetPackageFullName`, requiring the image to be exactly the expected package-local Node runtime and the package full name to equal the activated bootstrapper's package full name. It waits for the fixed inert timer process to exit with code zero and terminates/waits on error. No PID from child output or command-line input is used to reopen the process.

The MSIX activation integration now asserts these child identity fields. This is a package-inheritance experiment only. It does not authenticate a child-to-parent IPC channel, prove a cryptographic creator relationship, launch the Office Kit host, or close #140. The CI result must be checked on the exact resulting PR HEAD before reporting this experiment as passed. The package still uses an ephemeral self-signed CI certificate and reports production publisher trust and runtime PICE tamper blocking as false.


## Exact-head package-child validation — 2026-12-14

Code/test HEAD `279e25ffd491b149290caea2c642148b3b89db8b` passed CI [#49288921905](https://github.com/AndreVazao/office-kit/actions/runs/49288921905) in all four Ubuntu/Windows Node 22/26.13.1 jobs and visual regression [#49288922001](https://github.com/AndreVazao/office-kit/actions/runs/49288922001). Both Windows jobs passed the signed-MSIX prototype install and Windows Shell activation, then verified the package-local Node child through the exact process handle returned by `CreateProcessW`: `QueryFullProcessImageNameW` matched the expected package-local `node.exe`, `GetPackageFullName` matched the activated bootstrapper's package full name, and the inert child exited with code zero.

This confirms the package identity inheritance observed for this specific MSIX activation/launch path on GitHub-hosted Windows runners. It does not prove that Node can authenticate the creator of an IPC channel, does not implement host IPC, and does not launch the Office Kit host. The package still uses an ephemeral self-signed CI certificate; runtime PICE tamper blocking, commercial publisher trust, protected anti-replay, installer lifecycle and physical-PC acceptance remain unproven. Keep #140 open and PR #139 Draft.


## 2026-12-15 — MSIX direct-launch boundary experiment and browser timing hardening

- Added `--direct-package-node-launch` to `OfficeKit.ProcessIdentityLab` and wired it into the MSIX package-activation test. The lab runs as an un-packaged same-user process and attempts `CreateProcessW` directly against the installed package-local `node.exe`. The child payload is a fixed inert timer; it does not start the Office Kit host.
- Observed on Windows Node 22 and 26.13.1: direct creation was denied with Win32 `ERROR_ACCESS_DENIED (5)`; the test records `directLaunchAllowed=false` and `packageIdentityStatus=not_started`. In the same CI job, Shell activation of the MSIX bootstrapper successfully launched package-local Node; the parent queried the exact child process handle and verified the expected package image path and package full name, then observed exit code 0.
- This is evidence that the tested MSIX/PICE package boundary blocks an un-packaged same-user process from directly creating its packaged Node runtime, while the declared Shell activation route works. It strengthens the prototype's OS activation boundary. It is not proof of a production host launcher, authenticated IPC, runtime tamper blocking across every install mode, commercial publisher trust, or physical-device acceptance.
- The Avatar Studio external GLB playback acceptance was also hardened: removed the fixed 650 ms sleep and now polls actual timeline advancement every 100 ms with a bounded 5-second timeout and diagnostics (selected clip, timeline state, clip time, play label and player status). This addresses repeated timing-sensitive failures seen on main and PR branch while preserving the requirement that every clip actually advances.
- Exact PR #139 HEAD `bfe17a912bdc84dd0ec234a311a676b887f00b78`: CI [#49558897631](https://github.com/AndreVazao/office-kit/actions/runs/49558897631) passed all five jobs (Ubuntu/Windows Node 22/26 and Avatar Studio browser acceptance); visual regression [#49558898173](https://github.com/AndreVazao/office-kit/actions/runs/49558898173) passed. The direct-launch result was independently read from both Windows job logs and was identical for Node 22 and Node 26.13.1.
- Current main remains `eb8e091b99480cf223824f4e0e14e2a089223e9a`. PR #139 remains Draft and unmerged. The branch was 190 commits ahead and 0 behind main at this checkpoint.
- Production gates remain: #104 installer/update/recovery, #110 commercial publisher trust/provisioning, #140 System32 provenance and production launcher/handoff, #141 protected anti-replay high-water mark/TPM NV. The production resolver still derives SystemRoot/WINDIR from inherited environment; the GetSystemDirectoryW probe and MSIX experiment are not yet a production trust root or authenticated host channel. Do not mark production-ready.
- Universal remains backend-neutral; DGM-MAT and VST editions remain isolated. No VST/DGM-MAT backend repositories, credentials, trust stores or main-branch settings were changed.
