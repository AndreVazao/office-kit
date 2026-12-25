# Windows installation, update, licensing and recovery protocol

Status: design checkpoint; not an installer implementation or release approval.
Reviewed: 2026-11-29.
Scope: Universal, DGM-MAT and VST Office Kit editions. Backend repositories are out of scope.

## 1. Isolation invariants

Each installation has an immutable installation ID, an explicit edition identifier
(`universal`, `dgmat`, or `vst`), a package identity, and a versioned signed
installation manifest. An installation must never infer its edition from a mutable
environment variable, directory name, user input at launch, or the presence of
backend files.

The Universal edition must not ship DGM-MAT or VST adapter implementations or
backend-specific secrets. DGM-MAT and VST adapters remain separate composition
units. Neither adapter is an authorization authority: backend-confirmed state is
read-only unless a separately reviewed capability is explicitly introduced.

An update must not change installation ID or edition. A side-by-side edition
install must receive a distinct installation ID and isolated data/policy roots.
No installer operation may open backend credentials or start backend commands.

## 2. Install transaction

The proposed install transaction is ordered and fail-closed:

1. Validate OS version/architecture and the supported package identity before
   writing to the destination.
2. Verify package signature, publisher chain, revocation result and package
   integrity using the production trust policy. A development certificate is
   never accepted as a production publisher.
3. Create a new staging directory under a trusted, installer-controlled parent.
   Reject reparse points, unexpected existing content and path escapes.
4. Verify every staged file against the signed package manifest.
5. Provision the installation-scoped CNG policy key and signed publisher-policy
   envelope using an atomic, recoverable operation. Do not write a usable
   installation marker before policy provisioning is durable.
6. Apply least-privilege ACLs and verify the resulting security descriptors.
7. Atomically publish the staged installation and its manifest. If the platform
   cannot provide the required atomicity, use a journaled two-phase protocol and
   leave the prior installation authoritative until commit.
8. Record a durable transaction-complete marker only after all postconditions
   have been re-read and verified.

A failed step must leave either the previous valid installation intact or a
clearly quarantined incomplete staging transaction. It must not leave a partially
trusted installation that can start the host.

## 3. Update, rollback and crash recovery

Updates are staged beside the active version; in-place replacement of executable
files is prohibited. Before activation, verify package signature, publisher
policy, package identity, edition, installation ID, manifest hashes and required
OS capabilities.

The activation journal must contain a transaction ID, installation ID, edition,
old and candidate versions, package digest, state, and monotonic sequence. Journal
records must be integrity-protected and flushed before advancing transaction
state. The journal is recovery metadata, not an anti-replay anchor: issue #141
remains open until a protected high-water mark is implemented and tested.

Required states:

- `prepared`: candidate verified; active version unchanged.
- `policy_provisioned`: candidate policy/key state durably provisioned.
- `activated`: candidate is authoritative and all postconditions verified.
- `rollback_required`: candidate failed validation or activation.
- `rolled_back`: prior verified version restored and revalidated.
- `quarantined`: neither version can be trusted; ordinary startup is blocked.

Recovery must be idempotent. Re-running recovery after any crash point must not
delete user data, silently rotate installation identity, downgrade publisher
policy, or activate an unverified candidate. If the journal is missing, corrupt,
replayed, or inconsistent with the signed manifest and protected anchor, fail
closed and require an explicit repair flow.

The installer must never recursively delete a caller-supplied path. Data migration
must be versioned, bounded, and separately journaled. Rollback of binaries must
not imply rollback of user data or security policy.

## 4. Edition-specific data and adapter boundaries

- Universal: common office state, commercial entitlement state and universal
  capabilities only.
- DGM-MAT: DGM-MAT adapter configuration and opaque backend references only;
  credentials remain in the DGM-MAT backend.
- VST: read-only VST adapter configuration and opaque backend references only;
  no exchange credentials, trading authority, PAPER host command or real-order
  capability is introduced by installation/update.

Each edition receives a separate data root and access policy. A migration or
repair operation must verify that the source and destination have the same
installation ID and edition. Cross-edition migration is an explicit export/import
operation, never an installer side effect.

## 5. Commercial licensing lifecycle

The entitlement format must be signed by a production-controlled Ed25519
publisher key. The client embeds only the public verification key; no signing
private key is shipped. Entitlements bind at minimum product/edition, license ID,
seat limit, validity interval, entitlement version and permitted feature set.
Unknown fields or algorithms, invalid signatures, edition mismatches and expired
entitlements must fail according to an explicitly documented policy.

Activation/deactivation is a separate transaction from package installation.
It must be idempotent, auditable and safe under concurrent requests. A seat is
not released merely because a local SQLite row was deleted. Server-side seat
state, device binding, revocation, offline behavior, clock rollback and backup
restore semantics require an explicit commercial policy before implementation.

The current repository has entitlement/registry/store primitives, but the
Windows host does not yet complete production key provisioning, activation,
deactivation, seat accounting, expiry/revocation or restore validation. This
document does not claim those features are implemented.

## 6. Required automated and physical acceptance

The isolated installer test harness must cover:

- Fresh install for all three editions and rejection of edition/package mismatch.
- Same-version reinstall, upgrade, downgrade rejection and side-by-side install.
- Signature, publisher, revocation, manifest hash and package-integrity failures.
- Crash injection after every durable transaction boundary.
- Recovery after process termination, OS restart, disk-full and access-denied.
- Corrupt, missing, stale and replayed journals and policy envelopes.
- Rollback to the last verified binary without rolling back policy or user data.
- Reparse-point, junction, path traversal and concurrent directory replacement.
- Concurrent activation/deactivation, seat exhaustion, expiry, revocation,
  offline startup and backup restore.
- Preservation of user data and incident journal across repair/uninstall choices.
- Independent Universal/DGM-MAT/VST package and data-root isolation.

GitHub-hosted CI can validate deterministic package and state-machine tests. It
cannot establish physical Windows installer behavior, commercial publisher trust,
TPM-backed anti-replay, or user-PC recovery acceptance. Physical acceptance must
run on disposable Windows 11 machines for the commercial baseline; any Windows 10
support commitment requires a separately approved servicing/ESU/LTSC policy.

## 7. Release gate

This protocol is design-only. It does not create an MSI/MSIX installer, invoke
Windows deployment APIs, provision production CNG keys, activate licenses, or
perform recovery. Keep PR #139 in Draft. Do not enable ordinary host startup or
declare commercial readiness until issues #104, #110, #140 and #141 and the
physical install/update/repair/uninstall acceptance are closed.
