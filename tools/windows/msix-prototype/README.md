# MSIX bootstrap activation prototype

Status: experimental packaging and Windows Shell activation test; not a trusted production bootstrapper.

This directory packages the .NET diagnostic probe as a full-trust desktop MSIX
entry point. The manifest explicitly enables
`uap10:PackageIntegrity/uap10:Content Enforcement="on"`.

## Build

Run from the repository root on Windows with .NET 8 SDK and Windows SDK
(MakeAppx.exe) installed:

```powershell
pwsh -File tools/windows/msix-prototype/build-prototype.ps1
```

The build script publishes the probe self-contained for x64, creates the
development tile assets, and packs an **unsigned** MSIX. The build script itself
does not create certificates, change certificate stores, sign or install the
package.

The separate CI integration test
`tools/windows/msix-prototype/test-package-activation.ps1 -PackagePath <path>`
creates a short-lived self-signed development certificate matching the manifest
publisher, exports and imports its public certificate into the disposable
runner's `LocalMachine\\TrustedPeople` store, signs the MSIX with SignTool,
installs it with `Add-AppxPackage`, and activates the declared application
through Windows Shell's `shell:AppsFolder\\<PackageFamilyName>!OfficeKitBootstrapper`
identity. It then verifies the process/package identity and OS-derived system
directory before uninstalling the package and removing the temporary certificate
from both certificate stores.

The manifest publisher is deliberately a development-only identity. It is not
the Office Kit commercial publisher and must never be reused for a release.

The output directory must be new or empty. The build script refuses filesystem
roots, the repository root, directories containing the repository, reparse-point
outputs and non-empty directories. It never recursively deletes caller-owned
output. Use a fresh path for each build. The Windows CI runs the output-directory
safety tests before building the package.

## Latest automated evidence

On PR #139 code/test HEAD
`d161d80273787470d3e7a108e90e3325398745fb`, CI
[#46456959661](https://github.com/AndreVazao/office-kit/actions/runs/46456959661)
passed all four Linux/Windows Node 22/26.13.1 jobs. Both Windows jobs completed
the signed install/activation test. Visual regression
[#46456959708](https://github.com/AndreVazao/office-kit/actions/runs/46456959708)
passed on the same SHA. A documentation-only commit changes the PR head and
requires fresh checks before any merge decision.

## What this slice can prove

- MakeAppx unpacks the package and allows inspection of the manifest, executable
  and block map.
- The manifest declares a full-trust packaged desktop application and explicit
  PICE enforcement.
- In disposable Windows CI, Windows accepts the package after it is signed with
  the ephemeral self-signed development certificate trusted in that runner.
- Windows installs the package and activates the declared entry point through
  the AppsFolder Shell identity.
- The activated probe reports its package full name, package family name,
  install path, actual process image path and system directory obtained through
  `GetSystemDirectoryW`; the test compares these with installed package metadata.
- The installed package directory has the expected PICE Process Trust Label ACE,
  and the ordinary CI process cannot acquire a write handle to the protected
  bootstrapper executable.
- The test removes the installed package, activation marker and temporary
  certificate, and verifies that the package/certificate are no longer present.

The ACL/trust-label checks demonstrate an installed PICE protection boundary.
They do **not** simulate an offline or privileged on-disk modification, prove
that Windows runtime hash verification detects such a modification, or verify
the repair/remediation workflow. The test output therefore keeps
`runtimeTamperBlockingVerified=false`.

## What it does not prove

- Commercial publisher trust or deployment on a clean target machine without
  manually provisioned development trust.
- PICE runtime tamper blocking or Windows repair/remediation after package
  content is modified.
- A child Node process or Office Kit host is launched or authenticated.
- Authenticated parent/child IPC, publisher-policy provisioning, anti-replay,
  production update, rollback, repair, data retention or full installer
  lifecycle security.
- Physical Windows PC acceptance or the complete supported Windows SKU/build
  matrix.

The package and certificate are test-only. Do not connect this prototype to the
production resolver or ordinary host startup.
