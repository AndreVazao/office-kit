# Windows bootstrap-to-host handoff protocol

Status: security design checkpoint; no transport or production launch implementation.
Related: PR #139; issues #104, #110, #140 and #141.
Last reviewed: 2026-12-02.

## Objective

Define the security contract that must hold before the MSIX bootstrapper may launch a Node-based Office Kit host. The current bootstrapper remains a diagnostic probe. This document does not authorize wiring it into Universal, DGM-MAT or VST startup.

The handoff must establish all of the following independently:

1. Windows activated the expected signed package identity.
2. The bootstrapper executable is the exact executable inside the OS-reported package installation directory.
3. The host executable is the expected package-contained Node runtime and is launched by the verified bootstrapper.
4. The host can independently establish the identity of the bootstrapper process that created it; a PID, command line, environment variable, pipe name or self-reported JSON field is not sufficient.
5. The handoff is one-shot, bounded, versioned and bound to the installation ID and one explicit edition.
6. Missing, malformed, replayed, oversized, substituted or unverified handoff state fails closed before SQLite, publisher policy, credentials or backend adapters are opened.

## Transport decision: not yet approved

Do not use a predictable named pipe as the trust anchor. A pipe name plus a claimed PID is vulnerable to squatting, spoofed claims and PID reuse. A same-user process can also create a pipe and send a syntactically valid message.

A private inherited anonymous pipe or standard-input channel is a candidate for carrying the handoff, but inheritance alone is not authentication: an attacker can create its own child process and its own pipe. Any implementation must use an explicit process-creation handle allowlist and must prove the peer relationship and package identity independently at the receiving host.

Do not send a MAC key over the same unauthenticated channel and call the result authenticated. A nonce and sequence number prevent replay within a verified session; they do not prove who created that session.

Before choosing the transport, the implementation review must prove a documented Windows API path for the host to establish:
- the actual process that created it, not merely a caller-supplied parent PID;
- that process's live process handle and stable identity, avoiding PID-reuse ambiguity;
- its actual executable image path;
- its package family identity from the process token;
- that the executable image is inside the OS-reported package installation directory.

If this cannot be established reliably with supported/documented APIs and the intended Windows support matrix, stop and redesign the native entry point. Do not weaken the check to PID-only, path-only or same-user ACL-only validation.

## Message contract (after OS peer authentication exists)

The transport may carry one UTF-8 JSON frame, with a 4-byte unsigned little-endian length prefix and a hard maximum payload of 16 KiB. The receiver must reject zero length, oversized frames, truncated frames, trailing bytes, invalid UTF-8, duplicate JSON property names, unknown protocol versions, unknown fields and unknown operations.

Required envelope fields:
- `protocol`: exact supported protocol version.
- `operation`: fixed allowlisted operation, initially only `start-host`.
- `sessionNonce`: 256-bit cryptographically random value generated for this launch.
- `sequence`: exactly zero for the first and only bootstrap frame.
- `installationId`: canonical installation identifier provisioned by the trusted installer.
- `edition`: exactly one of `universal`, `dgmat`, `vst`.
- `packageFamilyName`: exact expected package family identity.
- `hostRelativePath`: fixed package-relative executable path; never an absolute caller-selected path.
- `arguments`: absent in the first version. No arbitrary command-line forwarding.
- `environment`: absent in the first version. The host derives trusted OS paths itself and receives no authority-bearing environment values.

The receiver must bind the message to the independently verified parent process/package identity and the package-relative host executable. It must not treat values inside the JSON frame as evidence of OS identity.

## Launch and lifetime rules

- Bootstrapper obtains System32 through `GetSystemDirectoryW`; it never trusts `SystemRoot`, `WINDIR`, `PATH`, current directory or caller-supplied paths.
- Bootstrapper resolves Node and host files only relative to the verified package directory.
- Process creation uses an explicit inherited-handle allowlist. No ambient handle inheritance.
- Child starts suspended where required to finish handle and job setup before execution; the exact sequence must be reviewed against the process-identity proof.
- Parent and child use a one-shot channel. The parent closes its write end after the single frame; child rejects a second frame.
- Parent process exit, channel closure before a complete frame, peer mismatch or failed signature/package verification terminates startup.
- No backend adapter, SQLite database, CNG publisher policy or credential vault opens until the host has verified the handoff and completed its own publisher-policy checks.
- No real-order or trading authority is introduced. VST remains read-only and its backend remains untouched.

## Required adversarial tests

The native Windows integration must prove all cases on each supported Windows build:
- legitimate Shell-activated package bootstrapper launches the expected package-contained host;
- direct launch of the Node executable without a valid bootstrapper relationship is rejected;
- direct launch of the bootstrapper outside a valid package activation context is rejected;
- forged `SystemRoot` and `WINDIR` do not alter System32 or executable selection;
- decoy `powershell.exe`, `whoami.exe`, `icacls.exe` in CWD and PATH are never executed;
- wrong package family, wrong publisher, wrong process image and image outside package are rejected;
- a same-user process cannot squat, substitute or replay the channel;
- a caller-supplied PID, command line, environment value or JSON field cannot impersonate the parent;
- PID reuse, parent exit, stale process handles and process-handle substitution are rejected;
- missing, duplicated, inherited-extra, malformed, truncated, oversized and trailing-data handles/frames are rejected;
- nonce replay, wrong sequence, duplicate frame, wrong installation ID and wrong edition are rejected;
- no SQLite, CNG policy, credential or adapter access occurs on any rejected path.

Tests must run without weakening package ACLs, bypassing PICE, modifying protected package bytes or mutating a developer's trust store. Use disposable CI package certificates and disposable Windows VMs for any destructive servicing experiments.

## Current evidence and explicit limits

PR #139 currently has a passing Windows Shell MSIX activation experiment and checks that the running diagnostic executable is inside the OS-reported package directory. The probe does not launch Node and does not authenticate a child process or IPC. The production resolver still derives System32 from inherited environment values.

Therefore:
- this document is a design contract, not implementation evidence;
- issue #140 remains open;
- issue #104 remains open for installer and atomic policy provisioning;
- issue #110 remains open for commercial publisher trust and the full certificate/revocation matrix;
- issue #141 remains open for protected monotonic anti-replay state;
- PR #139 must remain Draft until the implementation and adversarial tests pass on the exact same HEAD and physical-PC acceptance is complete.


## Implemented parser slice — 2026-12-01

`HandoffFrameProtocol` now implements a bounded frame decoder and a Windows CI self-test entry point. This is intentionally narrower than the envelope proposed above and does not change the transport decision.

The implemented parser currently accepts exactly these JSON properties: `schemaVersion`, `operation`, `nonce`, `sequence`, `installationId`, `edition`, and `packageFamilyName`. It requires schema version 1, operation `start_host`, a 64-character hexadecimal nonce, initial sequence zero, a canonical GUID installation ID, one of the three known editions, and exact equality with the installation/edition/package-family values supplied by the caller. It rejects duplicate or unknown properties, invalid UTF-8, zero/oversized/truncated frames, trailing frame bytes and malformed JSON.

The self-test now exercises 17 deterministic cases, including a valid frame and negative cases for duplicate/unknown fields, unsupported schema, unapproved operation, malformed nonce, wrong edition/install/package identity, non-zero sequence, trailing JSON/bytes, invalid lengths and invalid UTF-8. Both Windows Node matrix jobs execute this test.

**Security boundary:** the nonce is format-checked only; this parser does not generate entropy, maintain replay state, authenticate a sender, validate a process handle, establish parent/child provenance, provide an IPC transport, or launch Node. The sequence-zero check is not an anti-replay mechanism by itself. The JSON schema here is a parser test contract, not yet the final production envelope described in the design above. Keep the bootstrapper probe-only and keep PR #139 Draft until the independent OS peer-authentication proof, transport, replay protection and end-to-end adversarial tests exist.


## Exact-head parser and lab validation — 2026-12-02

Code/test HEAD `273ff9ce6f3217d6a52d013d048c840794e6b9b7` passed CI [#46891156096](https://github.com/AndreVazao/office-kit/actions/runs/46891156096) and visual [#46891156330](https://github.com/AndreVazao/office-kit/actions/runs/46891156330). Both Windows Node jobs executed the 17-case parser self-test and all three isolated process-identity demonstrations.

The non-zero initial-sequence case is a format rejection, not a replay test. The self-test output explicitly states `replayProtectionImplemented=false`; the parser has no state and accepts the same valid frame repeatedly. Nonce syntax is checked, but entropy generation, peer authentication, session binding and replay prevention remain unimplemented. The process lab does not supply an IPC transport or authenticate the creator. Keep the bootstrapper probe-only and PR #139 Draft.


## 2026-12-25 — selected-parent PICE bypass experiment

The MSIX prototype activation workflow now includes an additional negative test
against `PROC_THREAD_ATTRIBUTE_PARENT_PROCESS`:

- A real Shell-activated, package-identity-bearing bootstrapper remains alive for a
  bounded 20-second test window.
- The un-packaged lab opens its live process handle with
  `PROCESS_CREATE_PROCESS | PROCESS_QUERY_LIMITED_INFORMATION`.
- The lab verifies the handle's image path, package family and package full name
  against the installed prototype package before using it as the selected parent.
- It then attempts to create the protected package-local Node runtime using that
  selected parent handle and a fixed inert payload.
- The acceptance assertion requires `CreateProcessW` to fail with
  `ERROR_ACCESS_DENIED (5)`. Any successful creation or other error is a test
  failure, not a pass.

This experiment tests a previously unmeasured variant of the direct-launch boundary:
whether selecting a legitimate packaged parent handle can bypass the denial seen
when the un-packaged process uses its default parent. It does not infer a result
until both Windows CI jobs complete on the exact commit. If Windows permits this
creation, the workflow must fail and the trusted-entry design must be revised.

The result is still not an authenticated bootstrapper-to-host IPC implementation.
The production resolver still uses inherited environment variables for System32,
and the probe-only native `GetSystemDirectoryW` result is not consumed by Node.
Keep #140 open and keep PR #139 Draft regardless of this test result.
