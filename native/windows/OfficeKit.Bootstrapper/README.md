# Office Kit Windows bootstrap probe

This project is an isolated, probe-only first slice for the trusted-bootstrap investigation.

## What it does

- Calls the Windows API GetSystemDirectoryW directly to obtain the system directory.
- Queries the current process package identity through GetCurrentPackageFullName and GetCurrentPackageFamilyName.
- Queries the package install path through GetCurrentPackagePath and the running image path through GetModuleFileNameW.
- For a packaged process, requires the expected prototype package name and verifies that the actual process image is inside the OS-reported package install directory.
- Emits one JSON record for CI and local inspection, including the package path, process image path and containment result.
- When activated with package identity, starts the package's exact `node.exe` through `CreateProcessW`, then queries the returned process handle for the child's image path and package full name. It requires the Node child to carry the same package identity before writing a uniquely named diagnostic marker to LocalState.
- Does not read SystemRoot, WINDIR, PATH, the current directory or command-line values as a source of system-directory authority.

Run the unpackaged probe on Windows:

    dotnet run --project native/windows/OfficeKit.Bootstrapper/OfficeKit.Bootstrapper.csproj --configuration Release -- --probe

## MSIX activation integration

The Windows CI additionally:

1. Builds the unsigned prototype package and inspects its manifest and block map.
2. Creates an ephemeral self-signed code-signing certificate whose subject matches the prototype manifest publisher.
3. Imports the public certificate into the runner's Local Machine Trusted People store.
4. Signs the MSIX, installs it with Add-AppxPackage, and activates it through the Windows Shell AppsFolder identity.
5. Verifies the package full name/family name, OS-derived System32 path, OS-reported package install path and actual process image path.
6. Requires the running image to be the installed `OfficeKit.Bootstrapper.exe` inside that package directory.
7. The activated bootstrapper starts an inert five-second Node timer using the absolute package-local `node.exe` path; it queries package identity and image path through the live process handle returned by `CreateProcessW`, then waits for a successful exit.
8. Verifies that the installed manifest still declares Package Integrity Enforcement.
9. Uninstalls the package and removes the temporary certificate from the runner trust store.

The signing key and trust entry are generated per CI job and are not repository secrets or production publisher credentials. The activation script uses Windows PowerShell 5.1 because the Appx deployment cmdlets are Windows PowerShell components. Local execution requires an elevated disposable Windows environment because the test temporarily writes to the Local Machine Trusted People store; cleanup is enforced in the script's finally block.

## Explicit limits

This remains a diagnostic MSIX activation experiment, not a production installer or launcher.

- The package uses a development-only self-signed publisher.
- The bootstrapper launches Node only for an inert timer/process-identity probe; it does not launch the Office Kit host.
- The integration proves signed package installation and Windows Shell activation on the CI runner, not commercial publisher trust.
- The manifest declares Package Integrity Enforcement, but runtime tamper blocking has not been exercised.
- The Node-child experiment proves the package identity reported for the process created by the bootstrapper; it does not authenticate an IPC channel, prove an unforgeable creator relationship to a separately launched host, or pass authority-bearing state.
- It does not provision the installation CNG publisher-policy key or signed policy file.
- It does not implement upgrade, rollback, repair, retained-data policy or complete uninstall recovery.
- It does not replace physical-PC acceptance on the supported Windows versions.

A passing CI activation test is not evidence that the final Universal, DGM-MAT or VST installers are production-ready. Do not wire this probe into production launch paths.

## Packaged Node child identity probe — 2026-12-14

The packaged bootstrap probe now starts the exact `node.exe` inside the OS-reported package directory with `CreateProcessW`. It retains the `PROCESS_INFORMATION.hProcess` handle and queries `QueryFullProcessImageNameW` plus `GetPackageFullName` against that same live handle. The probe requires the returned image to equal the package-local Node path, the child package full name to equal the bootstrapper's package full name, and the child to exit successfully. The child executes only a fixed five-second timer; no Office Kit host, backend, credential or adapter is started.

Validated on code/test HEAD `279e25ffd491b149290caea2c642148b3b89db8b`: CI [#49288921905](https://github.com/AndreVazao/office-kit/actions/runs/49288921905) passed all four Ubuntu/Windows Node 22/26.13.1 jobs, and visual regression [#49288922001](https://github.com/AndreVazao/office-kit/actions/runs/49288922001) passed. Both Windows jobs passed the MSIX Shell activation and packaged Node child identity assertions. This demonstrates package identity inheritance for this specific CI launch path. It does not prove parent authentication to Node, authenticated IPC, PICE runtime tamper blocking, commercial publisher trust, anti-replay, installer lifecycle or physical-PC acceptance. A subsequent documentation-only commit still requires its own exact-head workflow check.


## Exact-head evidence refresh — 2026-11-29

Code/test evidence checkpoint (before this documentation-only refresh): `99535de77c77356bcb1b92c54bc90ea2b67b079a`. The six documentation updates below are later commits and require fresh exact-head CI and visual validation.

- Office Kit CI [#46156068893](https://github.com/AndreVazao/office-kit/actions/runs/46156068893): all four Ubuntu/Windows Node 22/26.13.1 matrix jobs passed. Both Windows jobs passed the MSIX output-directory safety checks, unsigned package build/unpack, ephemeral-certificate package signing/install/Shell activation, installed PICE process-trust-label inspection, write-handle denial check, native WinTrust/CNG tests and the Universal/DGM-MAT/VST portable bundle E2E tests.
- Visual regression [#46156068879](https://github.com/AndreVazao/office-kit/actions/runs/46156068879): passed on the same exact HEAD.
- The installed-package test reports `processTrustLabelAceVerified=true` and `packageExecutableWriteAccessDenied=true`. It deliberately reports `runtimeTamperBlockingVerified=false`: no offline/privileged package modification or Windows repair/remediation was simulated.
- The MSIX entry point remains a diagnostic probe. It does not launch Node, authenticate a host process, or establish parent/child IPC. The production SystemRoot resolver still consumes inherited SystemRoot/WINDIR; a matching forged pair can still select a decoy root. Issue #140 remains open.
- No protected monotonic publisher-policy high-water mark exists; the default anchor remains unsupported/fail-closed. Issue #141 remains open.

These checks apply only to this exact GitHub-hosted CI HEAD. They do not establish commercial publisher trust, physical-PC acceptance, production installer/update/repair/uninstall, runtime PICE tamper remediation, authenticated host handoff, or anti-replay. Keep PR #139 Draft and do not merge on this evidence alone.


## Validation rule for this documentation checkpoint

A CI or visual result is attributable to a revision only when the workflow's `head_sha` equals the PR's current head SHA. Runs started by earlier sequential documentation commits are historical and must not be used to approve this revision.


## Authenticated host handoff

The proposed host handoff contract is documented in [HANDOFF_PROTOCOL.md](./HANDOFF_PROTOCOL.md). The current executable remains a diagnostic probe and now launches Node only for an inert package-identity test; it does not launch the Office Kit host. A private inherited pipe is not considered authenticated by itself; the receiver must independently verify the creating process and package identity. No named-pipe/PID-only or same-user-ACL-only shortcut is accepted. Production handoff remains blocked until the OS peer-authentication proof and adversarial tests are demonstrated.


## Process identity API research

See [PROCESS_IDENTITY_API_RESEARCH.md](./PROCESS_IDENTITY_API_RESEARCH.md) for a documented-API inventory covering process image/package queries, process-handle lifetime, and explicit inherited-handle allowlisting. These APIs are primitives, not a complete creator-authentication proof. Parent-process attributes, PID claims and inherited pipes remain insufficient by themselves. The probe launches a package-local Node timer child and verifies its package identity through the process handle returned by `CreateProcessW`; no production launcher or authenticated host IPC is approved.


## Exact-head validation — 2026-12-02

The process-identity lab and strict frame parser were executed by both Windows Node matrix jobs on PR #139 code/test HEAD `273ff9ce6f3217d6a52d013d048c840794e6b9b7`. CI [#46891156096](https://github.com/AndreVazao/office-kit/actions/runs/46891156096) passed all four Linux/Windows jobs and visual regression [#46891156330](https://github.com/AndreVazao/office-kit/actions/runs/46891156330) passed on the same SHA.

The parser's 17 cases validate frame syntax and installation/edition/package binding only. Its output explicitly reports `replayProtectionImplemented=false`; identical frames can be decoded repeatedly. The process lab demonstrates parent-attribute spoofing, duplicated-handle identity and a valid substituted handle, but does not authenticate IPC or the actual creator. The executable remains a diagnostic probe and does not launch Node. No production launcher or authenticated handoff is approved.
