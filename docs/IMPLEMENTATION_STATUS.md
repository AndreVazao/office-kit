## Current global checkpoint — 2026-12-11 17:49 UTC

- **Main:** `027851c04ff1b23d239b90a06bfc4ef84aecf425`; no main changes were made in this checkpoint.
- **Repository governance:** the 2026-12-11 audit reports `main.protected=false`, protection disabled, required status-check enforcement off and no active ruleset. Issue #142 remains open. No administrative setting was changed; do not attempt direct-push probes.
- **PR #139:** exact audited code HEAD before this documentation checkpoint: `d2a4bbb70cafb9f4a1632a76d9100652ae9ac63a`; open, Draft, mergeable, 163 commits ahead and zero behind main. CI [#48303617833](https://github.com/AndreVazao/office-kit/actions/runs/48303617833) passed all four Ubuntu/Windows × Node 22/26.13.1 jobs. Visual regression [#48303617799](https://github.com/AndreVazao/office-kit/actions/runs/48303617799) passed on the same SHA. This documentation commit creates a new head; these checks must not be represented as validation of the new head until rerun.
- **Windows trust boundary:** issue #140 remains open. Production `windows-system-executable.mjs` still derives System32 from inherited `SystemRoot`/`WINDIR`; matching forged values remain possible. The .NET bootstrapper calls `GetSystemDirectoryW` but is a diagnostic probe only; it does not launch Node or establish authenticated IPC. The handoff parser is stateless, validates frame syntax/context only, and accepts an identical valid frame repeatedly. No authenticated sender/creator relationship or replay defense is implemented.
- **Anti-replay:** issue #141 remains open. The default monotonic anchor is unsupported; no TPM NV anchor or protected high-water mark exists. SQLite/WAL, `synchronous=FULL`, transactional journal and subprocess-crash tests do not establish physical power-loss safety or hardware rollback resistance. Physical TPM/power-loss acceptance remains pending.
- **Publisher/installer:** issues #104 and #110 remain open. No production installer/update path atomically provisions the installation CNG key and signed policy. Hosted CI uses ephemeral test certificates and does not establish commercial publisher trust, complete revocation behavior, runtime PICE tamper remediation or physical-PC acceptance.
- **Product boundary:** Universal remains backend-neutral. DGM-MAT and VST adapters/session/data roots remain separate. No backend repository, credential store, trust store, external infrastructure or Avatar Studio files were changed.
- **Decision:** keep PR #139 Draft and fail closed where publisher policy/trusted startup cannot be established. Do not merge on green CI alone. Next code milestone must prove a trusted OS-launched entry point and authenticated process handoff before wiring it into the production host; anti-replay and installer provisioning remain separate release gates.

# Implementation status

## Current global checkpoint — 2026-12-02 13:27 UTC

- **Main:** `027851c04ff1b23d239b90a06bfc4ef84aecf425`, unchanged since 2026-11-23. Last recorded main CI [#45221372710](https://github.com/AndreVazao/office-kit/actions/runs/45221372710) and visual [#45221372578](https://github.com/AndreVazao/office-kit/actions/runs/45221372578) passed on that exact SHA.
- **Repository inventory:** 94 branches, two open PRs (#139 and #108), ten open issues (#57, #58, #104, #109, #110, #121, #124, #140, #141, #142).
- **PR #139 code/test HEAD:** `273ff9ce6f3217d6a52d013d048c840794e6b9b7`, 157 commits ahead and zero behind main; open, Draft and mergeable. CI [#46891156096](https://github.com/AndreVazao/office-kit/actions/runs/46891156096) passed all four Ubuntu/Windows Node 22/26.13.1 jobs. Visual [#46891156330](https://github.com/AndreVazao/office-kit/actions/runs/46891156330) passed on the same SHA.
- **New test-harness hardening:** `ef2bf1f4e783dc20a218f8f900d17fc6f1a445a5` moves parent-spoof decoy-handle acquisition inside the cleanup scope, terminates and awaits a timed-out child, and waits for decoy termination. `273ff9ce6f3217d6a52d013d048c840794e6b9b7` renames the misleading `replayed-sequence` case to `nonzero-initial-sequence` and emits `replayProtectionImplemented=false`.
- **Windows lab evidence:** both Windows Node jobs passed the 17-case frame parser (16 rejected), parent-process-attribute spoof, duplicated-handle identity and substituted-handle demonstrations. These are isolated format/process demonstrations, not authenticated IPC or creator proof.
- **MSIX boundary:** both Windows jobs completed ephemeral self-signed package sign/install/Shell activation. Logs report `processTrustLabelAceVerified=true`, `runtimeTamperBlockingVerified=false` and `productionPublisherTrustVerified=false`. The certificate is temporary and trusted only on disposable hosted runners.
- **Bootstrap/replay boundaries:** the .NET executable remains a diagnostic probe and does not launch Node. No IPC transport or authenticated sender/creator relationship exists. The production resolver still derives System32 from inherited `SystemRoot`/`WINDIR` (#140). The parser is stateless and accepts identical valid frames repeatedly; nonce syntax is only format-checked. The default monotonic anchor remains unsupported; no protected policy high-water mark or TPM NV anchor exists (#141).
- **PR #108:** exact HEAD `37ec1fba32b6be879b448c9c511591947339549c`, 244 ahead/24 behind main, ten files confined to `avatar-studio/`. CI [#46815237512](https://github.com/AndreVazao/office-kit/actions/runs/46815237512) and visual [#46815237554](https://github.com/AndreVazao/office-kit/actions/runs/46815237554) passed on that exact SHA. Manual browser harness, likeness review and external GLB playback remain outstanding.
- **Governance:** branch-protection re-read returned HTTP 403 from the GitHub integration. Last accessible evidence in #142 reports `main.protected=false`; current state is not freshly verified. No repository settings or external infrastructure were changed.
- **Product boundary:** Universal remains backend-neutral. DGM-MAT and VST retain separate adapters, session/credential providers and data roots. VST remains read-only; PAPER controls and Tailscale remain blocked by #121/#124. No live backend or physical-PC validation is claimed.
- **Production gates:** #104 installers/lifecycle; #109 durable licensing; #110 commercial Authenticode/publisher provisioning; #140 trusted OS-root/launcher; #141 anti-replay; #142 main protection; #58 SQLite/TPM recovery; #57 live DGM-MAT; #121 backend-enforced PAPER-only; #124 private VST remote transport.
- PR #139 remains Draft. Do not merge on green CI alone: authenticated handoff, trusted OS-root, replay protection, commercial publisher provisioning, runtime PICE tamper remediation, full installer lifecycle and physical-PC acceptance remain incomplete.

## Historical checkpoint — 2026-12-01 13:03 UTC (superseded by 2026-12-02)

- **Main:** `027851c04ff1b23d239b90a06bfc4ef84aecf425`. CI [#45221372710](https://github.com/AndreVazao/office-kit/actions/runs/45221372710) and visual regression [#45221372578](https://github.com/AndreVazao/office-kit/actions/runs/45221372578) both passed on this exact main SHA. Main has not changed since that commit.
- **Repository inventory:** 94 branches, two open PRs (#139 and #108), and ten open issues (#57, #58, #104, #109, #110, #121, #124, #140, #141, #142). The repository reports 12 open issues including the two PRs.
- **PR #139 exact current head before this documentation refresh:** `d161d80273787470d3e7a108e90e3325398745fb`, 142 commits ahead and zero behind main; open, Draft and mergeable. CI [#46456959661](https://github.com/AndreVazao/office-kit/actions/runs/46456959661) passed all four Linux/Windows Node 22/26.13.1 jobs. Visual regression [#46456959708](https://github.com/AndreVazao/office-kit/actions/runs/46456959708) passed on the same SHA.
- **Windows integration evidence on PR #139:** both Windows matrix jobs completed the native bootstrap probe, process-identity lab, MSIX output-directory safety test, MSIX package build, ephemeral-certificate signing, LocalMachine TrustedPeople import, Add-AppxPackage installation, Windows Shell AppsFolder activation, package identity/path checks, PICE manifest declaration inspection, Process Trust Label ACE inspection, ordinary-process write-handle denial, package removal and certificate cleanup. Native WinTrust/CNG and the three edition portable-bundle E2E steps also passed.
- **MSIX evidence boundary:** the build script emits an unsigned prototype. The separate CI test signs that package with an ephemeral self-signed development certificate trusted only in the disposable runner, installs and activates it, then removes the package and temporary certificate. The test explicitly reports `runtimeTamperBlockingVerified=false` and `productionPublisherTrustVerified=false`. PICE runtime hash-tamper detection/remediation, commercial publisher trust and physical-PC acceptance are not proven.
- **Bootstrap boundary:** the packaged executable remains a diagnostic probe. It does not launch Node or the Office Kit host and has no authenticated parent/child IPC. The production resolver in `windows-system-executable.mjs` still derives its root from inherited `SystemRoot`/`WINDIR`; a hostile parent can provide matching decoy values. Issue #140 remains open. The process-identity lab demonstrates parent-process-attribute spoofing and duplicated-handle identity facts, not complete creator authentication.
- **Anti-replay:** the default monotonic anchor provider remains unsupported; no TPM NV index or protected policy-version/hash high-water mark is implemented. Issue #141 remains open and startup must remain fail-closed.
- **PR #108 exact head:** `2419786db75619376ea7a9e7ae1505abbe53d95d`, 242 commits ahead and 24 behind current main. CI [#46320367641](https://github.com/AndreVazao/office-kit/actions/runs/46320367641) and visual regression [#46320367628](https://github.com/AndreVazao/office-kit/actions/runs/46320367628) passed on that exact SHA. It remains Draft; all ten changed files are under `avatar-studio/`. Manual browser acceptance, likeness review, deformation stress and external GLB playback remain outstanding.
- **Governance:** branch metadata reports `main.protected=false`; the repository rulesets endpoint returned an empty list. Issue #142 tracks the missing PR/required-check protection. No repository settings or external infrastructure were changed.
- **Open production gates:** #104 isolated native hosts/installers and lifecycle; #109 durable licensing integration; #110 commercial Authenticode/publisher-policy lifecycle; #140 trusted System32/launcher boundary; #141 anti-replay; #142 main protection; #58 SQLite journal/TPM recovery; #57 live DGM-MAT session; #121 backend-enforced PAPER-only boundary; #124 private VST remote transport.
- Universal remains backend-neutral. DGM-MAT and VST retain separate adapters, session/credential providers and data roots. Portable bundles and hosted CI package experiments are not commercial installers, live backend E2E or physical-device acceptance.
- PR #139 remains Draft. Do not merge based on green CI alone: authenticated host handoff, production publisher provisioning, runtime PICE tamper remediation, anti-replay, full installer lifecycle and physical-PC validation remain incomplete.


## Historical checkpoint — 2026-11-26 14:06 UTC (superseded by 2026-12-01)

- **Main:** `027851c04ff1b23d239b90a06bfc4ef84aecf425`; push CI [#45221372710](https://github.com/AndreVazao/office-kit/actions/runs/45221372710) and visual [#45221372578](https://github.com/AndreVazao/office-kit/actions/runs/45221372578) passed on the exact SHA.
- **Inventory:** 94 branches, two open PRs (#139 and #108), ten open issues (#57, #58, #104, #109, #110, #121, #124, #140, #141, #142).
- **PR #139 implementation code checkpoint:** `26dcb98a2abbe2143615dd2182e4e71ea9903eb1` (70 commits ahead/zero behind main at the last comparison) passed CI [#45834056733](https://github.com/AndreVazao/office-kit/actions/runs/45834056733) in all four Ubuntu/Windows Node 22/26.13.1 jobs and visual regression [#45834056699](https://github.com/AndreVazao/office-kit/actions/runs/45834056699) on that exact code SHA. The subsequent documentation-only refresh has its own PR head and requires independent checks; query GitHub for the live head before any merge decision.
- **Windows Node 22:** the previous head `02433ff2f836ec0842eadff22c7ac6045e97678f` had one real failure (427 passed, 10 skipped, 1 failed) caused by a 15-second timeout in test-only PowerShell signer-certificate extraction. The correction uses an allowlisted absolute PowerShell path, sanitized environment, bounded 30-second timeout and a dedicated Windows CI step. The native test remains enabled and passed on `26dcb98`.
- **Bootstrap probe:** the .NET 8 `GetSystemDirectoryW`/`GetCurrentPackageFullName` probe passed normal and forged-environment tests on Windows runners. It is not a signed MSIX entry point, production launcher, Node handoff or authenticated IPC channel. Production resolver still trusts inherited `SystemRoot`/`WINDIR`; #140 remains open.
- **Anti-replay:** no protected policy-version/hash anchor or TPM NV provider exists. The default monotonic provider remains unsupported; #141 remains open and host startup stays fail-closed.
- **PR #108:** exact head `fc20d1dce8d3d6182906e7a0386255686a72b406`; CI [#45792318835](https://github.com/AndreVazao/office-kit/actions/runs/45792318835) and visual [#45792318876](https://github.com/AndreVazao/office-kit/actions/runs/45792318876) passed on that SHA. Branch is 225 ahead/24 behind main; ten changed files remain isolated under `avatar-studio/`. Real-browser, likeness, deformation-stress and external GLB acceptance are not complete.
- **Governance:** branch metadata reports `main.protected=false`; #142 tracks required PR and exact-head CI/visual enforcement. No repository settings were changed.
- **Remaining open gates:** #104, #109, #110, #140, #141, #142, #58, #57, #121 and #124. Issues #129 and #130 are closed.
- Universal remains backend-neutral; DGM-MAT and VST retain separate host compositions, adapters, session providers and data roots. Portable bundles are not production installers, live backend E2E or physical-device validation.
- PR #139 remains Draft; no merge. MSI/MSIX, commercial publisher trust, protected anti-replay, physical-PC installation and production readiness remain unproven.

## Historical integration status — 2026-11-23 (superseded by the 2026-11-26 checkpoint)

- **Runtime/code baseline:** `68bb09ea21ff03d40c74bee49666ea34aa79fa6e` before documentation-only PR #128. PR #128 was squash-merged as `ea3d1d1bc56c1e2e218b8ea55c1b87b4a3517408` from final PR HEAD `55584dfee94a532a7a92724e3b0da99de80ea400`; CI #45200949378 and visual regression #45200949448 passed on that exact PR HEAD. PR #128 changed only the four canonical documents; runtime code remains at the `68bb09ea` baseline.
- **Universal backend discovery — PR #127:** merged. Final PR HEAD `21d91276fc7d8e0c1bf39294ea5adb5712e7d929`; CI #45191831553 and visual regression #45191831480 passed on that exact SHA. The resulting main commit is `68bb09ea21ff03d40c74bee49666ea34aa79fa6e`.
- **Discovery validation scope:** Linux/Windows Node 22 and Node 26.13.1 passed. Windows jobs also passed native CNG, TPM response parser and Universal/DGM-MAT/VST portable-bundle E2E. Linux jobs skipped Windows-native steps. The merged module is a pure neutral contract; no live discovery connector, network probe, authentication or activation is implemented.
- **PR #117:** merged as `5ed0d6746d85414203d496d82cfff4c8ed12ed68` from final HEAD `c3eb712e4db502cc5bc0e46ca521e179aae69a45`. CI #45026524512 and visual regression #45026524556 passed.
- **PR #118:** merged as `c71a17728f0b2b35ac0fee5c96cc86575ce459cb` from final HEAD `57249326152a1c75454ba80f3ac683424d4501e0`. CI #45038656493 and visual regression #45038656428 passed.
- **PR #116:** merged as `540d7e3d4cec6ffe5df63587951c3c0b1d84a158`; environment-controlled publisher pin removed. Windows host remains fail-closed before SQLite until issue #110's authenticated installer policy exists.
- **PR #115:** merged as `65f556ffa3b69a84e930ea3e194bc29e1e187d82`. Its multi-process test uses two independent Node.js processes and real SQLite/WAL on one local host, but a deterministic test-only license verifier. It does not prove production signature trust, cross-PC/offline coordination, power-loss durability or physical-PC behavior.
- **VST Phase 1:** merged in PR #118. The VST edition has fixed cockpit GET endpoints plus authenticated `GET /observer/summary`; the control token is memory-only and payloads are redacted before reaching the renderer.
- **VST Phase 2:** PR #119 is merged as `99b6ea561931edfe2f57da14c629e84d0533471c` from final HEAD `b28f2250619d4cb1d6497a6a56f8ea468f702ab3`. CI #45042650476 and visual regression #45042650471 passed. The restricted authenticated `POST /assistant/message` bridge preserves backend request IDs, blocks exact PAPER control phrases and credential-like messages, separates 401/403/connectivity failures, reconciles unknown outcomes against `/research`, and never retries automatically.
- **VST Phase 3:** merged in PR #120 as `e864532170a7fbbe3a1255fe36ac9191b772a8c2` from final HEAD `3255148bf86b46c67c5cb9cbfa13642f0258d8fd`. CI #45062995087 and visual regression #45062995065 passed. Tasks and department evidence are derived from real backend responses; agent inventory remains unavailable and no progress is invented.
- **VST Phase 4:** blocked by issue #121. The current backend does not provide an atomic PAPER-only guarantee for start/pause/resume/stop. Office Kit must not expose controls that could affect REAL mode or route them through assistant messages.
- **VST Phase 5a:** merged in PR #122 as `ee3540c05ccf3f00478b8f2c67f9133c1a80ab42` from final HEAD `48114a47a113bd53b75aa2a2c061d0362db1a0f2`. CI #45064563249 and visual regression #45064563221 passed. Diagnostics and recovery are local to the adapter; recovery requires a fresh synchronized observer snapshot and cannot restart VST, renew credentials or write to the backend.
- **VST public health/auth boundary — integrated:** PR #132 (`2dcfcb6d892ebdcf454855d736a3dc086df31869`) separates public `GET /health` from private authenticated routes; the public request sends no `X-Token` and cannot reject the private session. CI #45207975655 and visual #45207975761 passed on the same final PR HEAD; issue #129 is closed. Issue #124 remains the separate remote-transport gate.
- **VST remote transport:** loopback-only `http://127.0.0.1:8765`; Tailscale/remote is disabled. Issue #124 requires verified Tailscale Serve HTTPS, paired-device credentials, server-side identity/scope/revocation and physical Windows/Android E2E. Raw LAN HTTP and arbitrary remote URLs remain disabled.
- **VST limits:** live E2E against a running VST instance remains pending. Analysis is routed explicitly to the Research queue; Central Memory is read-only until a backend handler exists. No VST backend code was modified by these Office Kit increments.
- **Universal remains backend-neutral.** DGM-MAT and VST keep separate host compositions, adapters, credentials and data roots.
- **PR #108** remains a separate Draft limited to `avatar-studio/`, current HEAD `fc20d1dce8d3d6182906e7a0386255686a72b406`. CI #45792318835 (four Linux/Windows Node 22/26.13.1 jobs) and visual #45792318876 passed on that exact SHA. The branch is 225 commits ahead and 24 behind main; browser harness, visual likeness, deformation stress and external GLB acceptance remain pending. Do not merge before reconciling with main and rerunning checks.
- **Open production/governance gates:** #104 native installers and platform lifecycle; #109 signed-license/host activation integration; #110 Authenticode/publisher policy; #140 trusted Windows system-root/launcher boundary; #141 publisher-policy anti-replay anchor; #142 main branch protection; #58 real TPM-backed anti-rollback and physical recovery; #57 live DGM-MAT session validation; #121 backend-enforced PAPER-only contract; #124 VST private remote transport and physical E2E. Issues #129 and #130 are closed by PRs #132 and #133.

This page records implemented work separately from planned or independently verified behavior.



## Historical integration status — 2026-11-15

- Main HEAD at this status update: `68be0150c8f5ecd5a59f28a99426110c0c9fed08` (PR #95 squash merge). No PR is currently open; issues #57 and #58 remain open.

- **Universal:** backend-independent core and source-package profile. It must not include DGM-MAT/VST adapter code or credentials.
- **DGM-MAT:** isolated read-only adapter/session and Windows CNG bootstrap composition are integrated. Live E2E against a running DGM-MAT instance, physical-PC validation and CNG-profile backup/recovery remain pending.
- **VST:** the isolated VST source package contains a read-only adapter and Windows host composition. It reads the verified cockpit GET allowlist through authenticated loopback with `X-Token`; the control token is memory-only for one owner-approved session and is cleared on disconnect/auth rejection/close. No write/trading capability is exposed; `executionAuthorized=false` and backend readiness remains `unverified`.
- VST adapter tests use injected token providers and fake HTTP responses. The VST host integration test verifies memory-only token lifecycle and the read-only cockpit snapshot contract; live VST endpoint compatibility, the full signed Windows host lifecycle and physical-PC validation remain pending.
- All three edition source tarballs are checked for positive and negative module membership. They are not OS installers.
- PR #77 was merged as `d0bcd59055202e7a845bb2b103cf91c72597a1b2`. On final PR HEAD `fe811f4d8b44ae81b4294bd2e108065212176bde`, CI #43226023576 passed Node 22 and Node 26.13.1 on Linux/Windows, including Windows native CNG/identity and portable bundle E2E; visual regression #43226023574 passed on Node 26.13.1. The package engine floor remains `>=22.5.0` because `node:sqlite` is still Experimental on Node 22 and Release Candidate on Node 26.


## Implemented in the current vertical slice
- Dependency-free JavaScript core for configuration validation and defensive normalization.
- Separation between local social simulation and backend-confirmed operational state.
- Missing/stale heartbeat handling that marks operational state unverified.
- Diagnostics routing for lost communication without inventing a diagnosis.
- Generic JSON preset with configurable departments and agents.
- Responsive browser preview with department selection, zoom control, selected-department focus zoom and overview reset, social idle animation, pause control, portrait/landscape responsive CSS, and a selectable per-agent local conversation panel with an explicit no-backend disclaimer. A mobile legibility pass now adds a readable selected-department detail card (description, floor and agent names) without forcing the whole-building overview to zoom in; landscape-small-height controls and spacing are compacted.
- Preview loads the generic JSON configuration instead of maintaining a separate hard-coded scene.
- Renderer-neutral scene engine with deterministic floor ordering, logical agent positions, viewport validation, fit scaling and zoom.
- Preview now imports the scene engine and applies its calculated fit scale on initial render, zoom changes and viewport resize via ResizeObserver/resize events.
- Preview geometry dimensions are aligned with the scene engine's logical roof/floor/foundation dimensions.
- Corrected scene anchoring: the scaled building is positioned at the viewport center and clipped within the viewport, preventing the unscaled 1200px layout box from shifting the visible building off-screen on narrow displays.
- Added source-level regression tests for centered scaling, overflow clipping, resize observer, and portrait/landscape responsive rules.
- Angular-diorama geometry now feeds a lightweight SVG shell in the browser preview: roof, right side, per-floor side bands and front-cutaway face are generated from renderer-neutral polygons. Screenshot artifacts from visual regression runs #61/#62 confirm the shell is rendered in portrait, landscape and desktop captures after fixing viewport initialization. The selected-department focus now applies a stronger 2.1x zoom and shares the same vertical camera offset between the SVG shell and interactive room layer. The selected-department detail card reports description, floor and agent names; the browser regression now explicitly checks that the card appears on selection and clears on overview reset. This remains an initial perspective layer, not a finished isometric renderer; phone overview labels remain small and need a better focused-room/readability pass. Geometry unit tests cover determinism, floor coverage, optional front cutaway and invalid dimensions.
- Renderer-neutral graphics quality profile contract: economy, balanced, detailed, cinematic and automatic profile resolution from conservative device hints.
- Browser preview now exposes a quality selector (automatic/economy/balanced/detailed/cinematic) and applies lightweight CSS-level animation/effect differences; automatic mode uses available device hints and updates on resize.
- Documented roadmap and safe future backend-discovery requirement.
- Core, scene-engine layout, and graphics profile tests using Node's built-in test runner.
- GitHub Actions CI workflow.

## Not implemented yet
- Production renderer or a 3D/pixel-art asset pipeline; the preview uses CSS-built placeholder characters. The SVG shell is an initial lightweight perspective treatment; it does not yet render room interiors as perspective polygons or provide true 3D assets.
- Full whole-building angular top-perspective/front-cutaway renderer and real per-avatar command delivery (including a configurable CEO avatar representing the user) are not complete; the preview now has an initial SVG shell only. The CSS preview now has a local-only per-avatar conversation demonstration, department focus zoom and overview reset. Visual regression run #42 confirms the chat panel is captured open, including the submitted test message; this remains a local-only demo, not production renderer or backend integration.
- Applying quality profiles to a real rendering pipeline; current profiles are policy data, not active GPU/texture controls.
- Runtime performance measurement and automatic quality adjustment based on measured frame time.
- Full renderer/GPU integration for graphics quality profiles; the current selector changes preview CSS effects only, not texture resolution, DPR, GPU workload or actual FPS target.
- Production command transport and live backend validation are not complete. DGM-MAT and VST currently expose read-only adapter paths only; neither authorizes commands or trading operations, and neither has a live-backend E2E gate recorded here.
- Backend discovery/search assistant; requirements only are documented in docs/BACKEND_DISCOVERY.md.
- Visual editor and import/export UI.
- Production infirmary scene; only state-routing policy exists in the core.
- Native Android/desktop packaging.
- Physical-device orientation tests remain pending. Visual regression run #42 (ID 41308561426) passed on Chromium and produced screenshot artifact ID 13084118255 for 390×844 portrait, 844×390 landscape and 1366×768 desktop, including open-chat captures. Manual inspection of `visual-portrait-390x844-chat.png` confirms the panel remains open and shows the test message and explicit local-only disclaimer. The building remains too small for comfortable reading at portrait overview scale; the desktop placeholder is still a flat CSS building, not the required angular cutaway.
- Benchmarks on physical phones, tablets, and desktop hardware.

## Verification
GitHub Actions run #122, ID 41308561429, completed successfully for the core checks. Visual regression run #42, ID 41308561426, completed successfully on commit 5467eb4822f7f31436645d1355073e0233bbe3a9 and produced artifact 13084118255; the portrait chat screenshot was manually inspected and confirms the corrected capture timing. After the corrected-import commit, CI run #134 passed and visual run #54 passed. The SVG shell integration is in commits 287901f and 2e622cd. Visual regression runs #61 and #62 (commit 86e0f6356d97de413ba1188c75e377b3a4b8b4f2) completed successfully and produced artifact 13086102640; manual inspection confirms the SVG shell renders in portrait, landscape and desktop. The renderer focus-offset alignment improvement is in commit cc293c1737e34224f49438bfd13b4b20ca0729fa. PR #2 merged after CI and visual regression both passed on latest commit 436e79e5fa5044811e8065e66fa2ec6a73ea1c0f. The follow-up branch adds explicit visual assertions for selected-department details and overview reset; its fresh CI/visual checks are pending. Earlier run #120 and visual run #40 remain historical evidence for the prior state. Earlier historical run records are retained below.
GitHub Actions run #50, ID 41291148536, completed successfully on commit 5a96970246aebc3abcb2d8203a64b8a1c2983afc. Syntax checks, all core/scene-engine/profile tests, and example JSON parsing passed after the preview integration.
GitHub Actions run #62, ID 41291442920, completed successfully for the preview quality-selector changes (commit 55031c9456533a579de459cdc7ead87a92b5edd3). GitHub Actions run #70, ID 41292191794, completed successfully for the centered-layout fix and source-level regression tests on commit f13f8233348134fc741e032ae5d170349d3d28ba. Visual regression run #2, ID 41293249440, succeeded and produced screenshot artifact ID 13077921682; all three viewport screenshots were inspected. This verifies the current preview layout only, not the final angular cutaway design or physical devices. The later focus-zoom/reset test additions still await CI.

## Design rules
- The core is authoritative for configuration and state interpretation; renderers consume its outputs.
- Local social activity must never become a claim that an agent is doing real work.
- Quality profiles may reduce detail and effects, but must not alter operational state, remove essential information, or compromise readable layout.


## Estado de proveniência visual (implementação inicial)
- A pré-visualização marca a atividade de cada personagem como “Simulado” e “não verificado”; o cabeçalho distingue simulação local de backend apenas declarado.
- Esta etiqueta não é um adaptador de backend nem prova de execução. O Office Kit ainda não recebe estados operacionais reais.
- Foi registada a revisão documental inicial do Deskforce em `docs/REFERENCE_DESKFORCE.md`. Não foi copiado código nem asset desse projeto nesta fase.
- Verificação automatizada desta alteração: pendente de CI e regressão visual do PR.


## Contrato neutro de estados — fase em curso
- Implementado em branch `feat/backend-state-contract`: módulo puro `runtime-state.mjs`, versão de schema 1, vocabulários explícitos para agente/tarefa, validação de proveniência estrutural e timestamp, TTL configurável e derivação de `live`, `stale`, `synchronizing`, `disconnected`, `connecting` e `error`.
- Dados de agente/tarefa só são expostos como estados confirmados quando o snapshot está fresco e sincronizado; nos restantes estados, o campo visual passa a `unknown`.
- Testes adicionados para snapshots válidos/inválidos, timestamp expirado/futuro, reconexão e estados desconectado/erro.
- Limitação importante: validação estrutural não autentica a origem. Ainda não há adaptador de backend, ligação real, heartbeat nem comandos.
- CI e regressão visual desta branch: ainda não verificados nesta atualização.


## Ciclo de vida de sessão runtime — incremento em revisão
- Adicionado `packages/scene-engine/src/runtime-session.mjs`: controlador determinístico sem sockets, dependências de rede ou execução de comandos.
- Estados implementados no controlador: `connecting`, `synchronizing`, `live`, `stale`, `disconnected` e `error`. Uma sessão só passa a `live` depois de receber snapshot válido, fresco e sincronizado; heartbeat isolado nunca promove uma sessão por sincronizar.
- Timeout de heartbeat, desconexão, falha de transporte e snapshot inválido retiram a confirmação dos estados operacionais e convertem agentes/tarefas para `unknown`.
- Reconexão exige novo snapshot; não se reutiliza o estado anterior como prova de atividade atual.
- Testes adicionados para arranque, heartbeat expirado, reconexão, snapshot inválido, heartbeat antes da sincronização e falha/desconexão.
- Limite: este é um controlador puro para adaptadores e testes. Não implementa transporte nem heartbeat de rede real e não autentica a origem. CI e regressão visual do PR ainda por executar.


## Simulador genérico de runtime — incremento em revisão
- Adicionado `packages/scene-engine/src/runtime-simulator.mjs`, um simulador determinístico e independente de backend sobre `RuntimeSession`, sem transporte de rede, credenciais, dependências específicas ou execução de comandos.
- Regista eventos sequenciados e emite snapshots neutros v1. IDs duplicados são ignorados; snapshots antigos permanecem sem confirmação; reconexão exige novo snapshot sincronizado.
- Adicionados testes em `packages/scene-engine/test/runtime-simulator.test.mjs` para arranque, sincronização, snapshots duplicados/antigos, heartbeat, reconexão, histórico e dados inválidos.
- O simulador foi incluído nas verificações de sintaxe do pacote.
- CI e regressão visual deste PR e pós-merge ainda têm de passar. Os testes foram escritos, mas não executados localmente neste ambiente.
- Office Kit continua genérico: não existe ligação automática ou fixa a VST, DGM-MAT ou qualquer backend. Descoberta, seleção e instalação de adaptadores são fases futuras.


## Contrato público de adaptadores — incremento em revisão
- Adicionado `adapter-contract.mjs` com API versionada, métodos mínimos, metadados e capacidades conhecidas.
- Modo seguro por omissão: somente leitura. Comandos são capacidade explícita, não fazem parte da interface mínima e exigem autorização externa.
- Adicionado normalizador de envelope de eventos com sequência monotónica, timestamp e rejeição de eventos repetidos, fora de ordem, expirados ou com timestamp futuro.
- Testes adicionados para contrato mínimo, capacidades inválidas, envelope, sequência, validade temporal e timestamps numéricos.
- CI e regressão visual deste PR ainda pendentes; a validação estrutural não autentica adaptadores.


## Gateway de adaptadores — incremento em revisão
- Adicionado `AdapterGateway` para ligar um adaptador explicitamente escolhido à `RuntimeSession`.
- Valida a interface, obtém snapshot inicial antes de considerar estado confirmado e processa envelopes de evento com sequência e idade.
- Falhas de ligação falham em segurança; desligar limpa subscrições. Não existe descoberta automática, autenticação integrada, transporte próprio ou execução de comandos.
- Testes adicionados para adaptador válido/inválido, falha de ligação, duplicados, ordem, expiração, heartbeat e limpeza de subscrição.
- CI e regressão visual ainda pendentes; identidade/autorização continuam responsabilidade do anfitrião.


## Catálogo de adaptadores — implementação em revisão
- Adicionado `AdapterCatalog`: registo explícito em memória, validação do contrato, IDs únicos, listagem/filtro de capacidades, descrição, seleção por ID e remoção.
- A seleção verifica capacidades exigidas e devolve o adaptador registado sem executar `connect()`.
- Não existe descoberta de rede/disco, importação dinâmica, autenticação integrada ou ligação automática.
- Testes cobrem registo válido/inválido, duplicados, filtros, requisitos de capacidade, metadados defensivos e remoção.
- CI e regressão visual do PR ainda não executados nesta atualização.

## Incremento atual — adaptador genérico de demonstração

- Adicionado packages/scene-engine/src/generic-demo-adapter.mjs: adaptador de referência em memória, contrato v1, capacidades exclusivamente de leitura, snapshots sequenciados e eventos determinísticos.
- O host pode registar e selecionar o adaptador através de AdapterCatalog, e ligá-lo explicitamente através de AdapterGateway; selecionar continua sem ligar automaticamente.
- O adaptador permite alterar estados de agentes/tarefas, emitir heartbeat, simular falha de transporte e injetar envelopes para regressões de sequência/origem.
- Adicionado packages/scene-engine/test/generic-demo-adapter.test.mjs cobrindo seleção sem ligação, snapshot inicial, atualização de agentes/tarefas, heartbeat/timeout, eventos duplicados/fora de ordem/origem incorreta, falha, limpeza e reconexão.
- Incluído o novo módulo na verificação de sintaxe do script npm run check.
- Limites: implementação local/determinística; não autentica criptograficamente, não implementa transporte real, não envia comandos e não substitui a autorização do host.
- Estado de validação deste incremento: código e testes adicionados ao branch; CI e regressão visual ainda pendentes no HEAD final do PR. Não há execução local declarada nesta sessão.
- PR #12 foi integrado por squash no commit 93afbe9cc89092f08984380703eaae822147e5fc. A consulta do conector a workflows pós-merge não devolveu runs, porque a função disponível filtra execuções acionadas por pull request; estado de CI da main nesse SHA permanece por confirmar por outra via.



## Avatar Studio — estado e limites

- Requisito aceite: avatares configuráveis com apresentações humana masculina/feminina, robótica masculina/feminina e opções neutras/personalizáveis.
- Requisito aceite: personalização de cabelo, olhos, rosto, tom de pele, proporções, roupa, acessórios, cores e animações, condicionada às capacidades do modelo/renderer.
- Requisito aceite: fotografia de referência opcional; após upload e consentimento, o sistema determina automaticamente a apresentação visual e guarda o avatar gerado, sem pedir escolha de estilo. O utilizador pode ajustar manualmente o resultado depois.
- Separação obrigatória: Avatar é identidade visual; Agent é identidade/runtime do backend. A associação entre ambos é explícita e pode ser alterada.
- Privacidade obrigatória: consentimento explícito, fornecedor de geração identificado, fotografia original não retida por omissão, opção de eliminação e nenhuma partilha automática com backends de agentes.
- Estado real: ainda não existe Avatar Studio, pipeline de modelos 3D, editor de traços, importação de fotografia nem geração de avatar por fotografia. O preview atual continua a usar personagens CSS de placeholder.
- A geração por fotografia dependerá de escolher e integrar um serviço/pipeline adequado; não se declara qualidade, semelhança ou execução local antes de testes reais.

## Modelo de instalação e privacidade — requisitos aceites

- Office Kit será distribuído como software instalável/licenciável em cópias independentes por utilizador/cliente.
- Cada instalação terá armazenamento e configuração próprios; não existe ligação, partilha ou sincronização entre instalações por omissão.
- As funcionalidades locais devem operar sem conta central, backend externo ou Internet.
- Qualquer backend ou serviço externo será opcional e ligado manualmente pelo proprietário, com autenticação/autorização explícitas.
- Não haverá telemetria nem envio dos dados do escritório ao fornecedor por omissão. Backup, exportação, migração ou sincronização futura serão operações explícitas.
- Estado: requisitos documentados; isolamento de instalações, instaladores comerciais e mecanismos de licenciamento ainda não implementados nem verificados.


## Requisitos aceites — instalação gráfica adaptativa

- Objetivo visual máximo: renderer 3D avançado/realista, com níveis progressivos até chat/2D, diorama/pixel e 2.5D/isométrico.
- O instalador deve avaliar as capacidades reais de cada dispositivo e instalar todos os níveis gráficos compatíveis, não apenas o nível mais alto.
- O modo inicial é escolhido automaticamente entre os níveis validados; o utilizador pode fazer fallback manual para qualquer nível inferior instalado ou regressar ao automático.
- Catálogo de avatares e identidade visual são universais e independentes do renderer. Cada avatar pode ter variantes/LOD para vários modos; a ausência de asset avançado não remove o avatar.
- Estado: requisitos documentados; avaliador, manifestos, pacotes por capacidade, instalação seletiva, fallback runtime e renderers 3D avançados ainda não implementados.

## Requisitos aceites — federação privada multi-computador

- Cada instalação mantém o seu escritório e dados locais, podendo funcionar isoladamente sem Internet ou serviço central.
- O proprietário pode autorizar explicitamente vários nós/computadores da mesma organização privada a comunicar através de LAN/rede privada.
- Cada nó pode representar um departamento ou edifício; uma instalação agregadora pode mostrar uma cidade/organização unificada com vários edifícios e equipas.
- A federação não é pública nem automática: exige identidade de nó, confiança mútua, autenticação, autorização granular e possibilidade de revogação.
- A vista agregada é uma projeção; cada backend local mantém autoridade operacional. Estados remotos perdem confirmação quando a ligação expira. Animações de deslocação/conversa entre edifícios são visuais, salvo confirmação operacional explícita.
- Não há relay/cloud obrigatório, telemetria ou comunicação externa por omissão. Organizações diferentes e instalações não associadas permanecem isoladas.
- Estado: contratos de federação e identidade criptográfica inicial já implementados; keystores persistentes, metadata store durável, onboarding/aprovação de peers, providers de rede, agregador multi-escritório, topologia/cidade e testes de rede continuam por implementar.

## Descoberta automática e conectividade — requisito aceite, não implementado

- Objetivo UX: o utilizador não introduz IPs, portas ou DNS. O Office Kit tenta LAN e redes privadas já configuradas e oferece onboarding guiado para opções adicionais.
- Tailscale é um provider opcional de transporte/descoberta para instalações já autenticadas; MagicDNS pode evitar a necessidade de conhecer IPs. A integração não pode conter OAuth client secrets/auth keys, provisionar dispositivos ou alterar o tailnet sem consentimento e autorização.
- Um rendezvous HTTPS opcional com nome/slug da organização pode registar presença e metadados mínimos. Pode ser alojado na infraestrutura do cliente, incluindo Vercel quando adequado, ou num serviço hospedado explicitamente escolhido pelo cliente.
- Rendezvous não é transporte: tráfego real requer overlay privado, conexão direta/P2P ou relay dedicado autorizado. Vercel não é assumida como VPN nem como relay genérico. WebSockets suportados pela plataforma não removem a necessidade de armazenamento partilhado, reconexão e coordenação distribuída.
- Aprovação explícita de nós, identidade criptográfica, permissões granulares, revogação e isolamento entre organizações são obrigatórios. Descobrir um nó nunca lhe dá acesso automaticamente.
- Modo standalone e operação local continuam disponíveis sem Internet, Tailscale, Vercel ou serviço central.
- Estado real: contratos neutros iniciais implementados em `packages/scene-engine/src/federation-contract.mjs`, com testes em `packages/scene-engine/test/federation-contract.test.mjs`. Incluem validação de identidade pública, fingerprint SHA-256, capabilities, hints de transporte, leases limitadas/expiráveis e envelopes de eventos v1, além de interfaces abstratas para providers. Estes contratos não fazem I/O, não autenticam peers, não criam chaves e não implementam LAN, Tailscale, rendezvous, relay, onboarding ou autorização. CI ainda tem de validar o novo HEAD.


## Identidade criptográfica de nó — estado consolidado
- PR #16 integrado: `NodeIdentityManager` usa Ed25519, fingerprint SHA-256, desafios nonce com audiência/expiração, prova de posse, rotação e revogação.
- PR #17 integrado: `docs/SECURE_STORAGE.md` define os requisitos de providers persistentes para Windows, macOS, Linux, Android e browser; continua a ser especificação, não implementação nativa.
- O ciclo de vida revisionado está em `main`: `NodeKeyStoreProvider.hasKey/getCapabilities`, metadata CAS, rejeição de providers efémeros/exportáveis em produção, limpeza de chaves após falhas, tombstones e reconciliação de pendências.
- PR #33 integrada: `SqliteNodeIdentityMetadataStore` persiste metadados públicos e handles opacos, isolados por `installationId`; não armazena chaves privadas.
- A store SQLite recebe uma conexão do host. O provider `WindowsCngP256KeyStore` e o helper .NET já fornecem chaves ECDSA P-256 persistentes, não exportáveis e isoladas por installation ID no Microsoft Software KSP; `createWindowsNodeIdentityRuntime` compõe esse provider com metadata e replay stores SQLite apenas no entrypoint Windows. O host continua responsável pela conexão/ficheiro SQLite, ACLs, cifragem, backups e ciclo de vida do helper. macOS Keychain, Linux Secret Service/PKCS#11, Android Keystore e browser CryptoKey persistente continuam por implementar.
- `EphemeralEd25519KeyStore` é exclusivo de testes/sessões efémeras e é rejeitado em configuração de produção.
- PR #36 integrada: testes de integração do manager com SQLite real, reabertura da base e reconciliação de limpeza pendente. O provider de chaves usado nessa suite era deliberadamente efémero/test-only; a validação posterior do provider CNG persistente e da factory Windows está registada abaixo.


## Pipelines de build por edição — adicionados ao branch ativo
- Criados `.github/workflows/build-universal.yml`, `build-dgmat.yml` e `build-vst.yml`.
- Os três workflows só aceitam `workflow_dispatch`; não são disparados por push/PR/schedule/release. Cada edição tem grupo de concorrência próprio, sem cancelar builds em curso.
- Criado `scripts/build-edition.mjs`: valida o perfil através de `createProductProfile`, gera `edition-manifest.json` sem IDs/segredos reais e empacota a distribuição de código-fonte com `npm pack`.
- Cada workflow executa `npm run check` antes do empacotamento e publica o artifact correspondente durante 14 dias.
- Limite: estes artifacts são source packages perfilados, não instaladores Windows/Android nem prova de integração real com DGM-MAT/VST.
- Não executar os workflows automaticamente a cada commit. A validação de cada pacote será iniciada manualmente em marcos estratégicos.
- A CI automática existente do PR #19 detetou um defeito real no teste de perfis (sequências `\
` literais); corrigido no branch antes da nova validação.


## Adaptador DGM-MAT GET-only — branch em revisão
- Adicionado `packages/scene-engine/src/dgmat-readonly-adapter.mjs`, compatível com o contrato de adaptadores v1.
- Endpoint limitado a loopback HTTP, rotas GET allowlisted `/runtime/status` apenas, token de sessão curto fornecido por provider seguro externo.
- Não faz bootstrap, pairing, armazenamento de credenciais, WebSocket ou chamadas de escrita. Capacidade única: `read_state`.
- Polling serializado com intervalo configurável e timeout limitado; 401/403, redirects e respostas inesperadas falham fechados.
- A resposta atual `/runtime/status` não tem watermark de frescura de origem. O adaptador mantém o snapshot como `synchronizing` e não publica agentes/tarefas como confirmados.
- Testes unitários cobrem loopback, sessão injetada, GET-only, allowlist, sanitização, estado não verificado e rejeição de sessão.
- O provider de sessão e a composição CNG DGM-MAT-only foram posteriormente ligados no host Windows e integrados na PR #72. Continua pendente um watermark autoritativo que prove sincronização atual; o estado fica unverified até live E2E contra DGM-MAT e validação no PC físico.


## DGM-MAT endpoint security hardening — 2026-11-04
- PR #20 merged (`6c5f8ed088741dacc667c96775f7806edb10500d`): initial read-only DGM-MAT adapter.
- PR #21 branch `fix/dgmat-loopback-endpoint-hardening`: restrict endpoint to HTTP loopback port 8181 and root URL only; remove unused health route from allowlist; add tests for alternate ports, paths, query, credentials and HTTPS.
- The session provider/OS keystore and authoritative source freshness contract remain outstanding. No live PC E2E claim.


## DGM-MAT local session provider — 2026-11-04
- New branch `feat/dgmat-local-session-provider` implements `DgmMatLocalSessionProvider` for the documented `POST /auth/session` contract.
- Bootstrap credential is supplied by an injected host keystore provider, used only for loopback exchange, and never cached by Office Kit; access token remains memory-only and is refreshed before expiry.
- 401/403 from the read-only adapter invalidates the injected session cache. Added unit tests for endpoint restrictions, request contract, concurrent exchange, expiry, invalidation and fail-closed responses.
- Historical note: the CNG bridge and DGM-MAT-only host composition were subsequently integrated in PR #72. Live DGM-MAT and physical-PC validation remain pending.


## Comercialização e assinatura — implementação em curso
- Adicionado contrato de entitlement offline com schema versionado, Ed25519, datas UTC, edição/plano, features, licença perpétua e limite explícito de instalações.
- Verificação delegada a provider confiável do host; não há chave privada no cliente. A função de capacidade de lugares exige contagem proveniente de registry durável/atómico.
- Ainda não existem emissão/assinatura de licenças, checkout, billing, registry de ativações, UI de ativação, app Android/Windows nativa nem pipeline de assinatura de releases.
- Modelo comercial inicial documentado: Personal 1, Small Team 10, Business 50, Enterprise volume negociado; preços dependem de pesquisa e custos reais.


## Ativação e limite de instalações — em desenvolvimento
- Implementado módulo `LicenseActivationRegistry` com contrato explícito de transação atómica por licença, ativação idempotente, bloqueio ao atingir o limite, desativação idempotente e listagem sem fingerprint.
- Testes usam store em memória serializado apenas como double; não é provider de produção e não prova consistência entre computadores.
- O core agora valida datas UTC de calendário estritas, incluindo dia/mês e ano bissexto.
- Falta provider durável/partilhado, keystore nativo, UI de ativação, serviço de emissão e pipeline de vendas.


## Persistência SQLite — estado em 2026-11-07
- [x] Adaptador SQLite host-injected com transação `immediate` e serialização JSON (PR #27).
- [x] Evitar UPSERT em transações sem alterações (PR #28).
- [x] Detetar mutações in-place por comparação de snapshots (PR #29).
- [x] Testes com o motor SQLite real, ficheiro temporário, reabertura de conexão e rollback de updater inválido (PR #30).
- [x] Concorrência e bloqueios entre conexões independentes no mesmo processo (PR #31).
- [x] Exclusão de escritores em processos Node.js separados com `BEGIN IMMEDIATE` (PR #32).
- [x] Persistência de metadados públicos de identidade, isolamento por instalação e CAS revisionado (PR #33).
- [x] Recuperação após terminação abrupta de processo durante transação SQLite WAL, com preservação do último commit e `PRAGMA integrity_check` (PR #37; CI/visual verdes no HEAD `6b99b093a0912d705cea551f8bcf3e020ef584ab`).
- [ ] Perda física de energia/falha do armazenamento, ACLs do sistema operativo, encriptação, backup e restore.
- [ ] Host nativo Windows com localização de dados, ACLs e integração DPAPI/CNG/Windows Credential Manager.
- A store recebe a conexão do host; ainda não existe host/instalador nativo de produção.


## SQLite identity metadata persistence — integrado
- PR #33 integrada em `10f386081118c0951ac23deeeedba5b83af1156e`; CI e regressão visual passaram no HEAD `737adf3aeeea804a278d60dd81792226f5adbea3` e no merge commit.
- `SqliteNodeIdentityMetadataStore` usa conexão SQLite fornecida pelo host, separa registos por `installationId` e aplica CAS revisionado em transação imediata.
- Metadados corrompidos, revisão divergente e mudança de instalação são rejeitados. Só são persistidos dados públicos e handles opacos; nunca chaves privadas.
- Testes da store usam o motor `node:sqlite` real em base temporária. O adaptador é um wrapper de teste sobre `DatabaseSync`, não um teste do driver better-sqlite3 nem de host nativo.
- PR #36 (`feat/sqlite-identity-lifecycle-validation`) acrescenta testes do ciclo de vida do manager com reabertura da base. CI e regressão visual passaram no HEAD `1503db41f7be669c67d7f9b94070f83cffe6af10`; a suite usa keystore efémero no mesmo processo e não prova persistência de chaves após reinício.


## Integração do ciclo de vida da identidade — CI e regressão visual aprovadas
- Adicionado teste de integração `node-identity-sqlite-lifecycle.integration.test.mjs`: cria identidade, fecha/reabre a base SQLite, instancia novo `NodeIdentityManager`, valida identidade pública e prova Ed25519, executa rotação, reconciliação e revogação.
- O teste usa `EphemeralEd25519KeyStore` mantido no mesmo processo para isolar a persistência dos metadados; não prova persistência de chaves entre processos nem um keystore de sistema operativo.
- PR #36 integrada por squash no commit `e68e9ee434ab9a6af7b0a6e9b73de318da4065c1`; CI run `42381571495` e regressão visual run `42381571523` passaram no HEAD final `4a95875df759c7df37701568a5910bd7abb62125`. A suite carrega `node:sqlite` dinamicamente e ignora apenas esta integração em Node 20, mantendo a compatibilidade declarada.


## Recuperação SQLite após terminação abrupta — incremento em validação
- Adicionado teste de integração que usa SQLite real em ficheiro e modo WAL; um processo filho executa o UPDATE de metadados dentro de `BEGIN IMMEDIATE` e é terminado antes de `COMMIT`.
- Após reabrir a base, o teste exige que a revisão anterior continue intacta e que `PRAGMA integrity_check` devolva `ok`.
- Isto cobre recuperação após terminação do processo com transação não confirmada; não prova perda física de energia, falha do disco/controlador, ACLs, cifragem ou backup/restore.
- PR #37 integrada por squash em `9cc92f3ed6be21d1140ce9fe76f843d5186fc9b4`; CI run `42382078748` e regressão visual run `42382078743` passaram no HEAD `6b99b093a0912d705cea551f8bcf3e020ef584ab`.


### Identidade — proteção contra replay de challenges
- Adicionados stores de nonce one-time em memória e SQLite.
- O manager consome atomicamente o nonce antes de assinar; reutilização é rejeitada.
- O store SQLite usa chave primária única e transação imediata para coordenar processos que partilham a mesma DB; entradas expiradas são limpas durante o consumo.
- Keystores persistentes exigem store de replay persistente. O store em memória só é permitido no modo explicitamente efémero/teste.
- CI valida persistência através de duas ligações SQLite e reabertura da DB. Isto não substitui validação do verificador remoto nem testes de power-loss/Windows nativo.


## CI nativa em Windows e Linux — em validação
- A workflow principal executa a suite completa em `ubuntu-latest` e `windows-latest`, com Node.js 22.
- A primeira execução Windows encontrou um defeito no teste SQLite multi-processo: converter `URL.pathname` com `pathToFileURL` duplicava a unidade do disco (`D:\\D:\\...`). A construção foi corrigida para usar diretamente `new URL(..., import.meta.url).href`.
- HEAD final do PR #41 (`afbae1a07730509175c3e1d9742d76e4019e12a2`): CI run `42383828000` passou nos jobs `core-tests (windows-latest)` e `core-tests (ubuntu-latest)`; regressão visual run `42383827922` passou e produziu o artifact `13578343670` com seis capturas desktop, landscape e portrait, com/sem painel de conversa. Cada runner executou 147 testes, 147 pass, 0 fail e 0 skipped. O PR foi squash-merged em `2d9c4cbcdeeddcfa718d736ef3a04ce9f39b44ab`; CI pós-merge run `42383940775` e visual run `42383940809` também passaram no SHA de main. Runner Windows é CI nativa automatizada, não teste de instalação em máquina física nem prova de CNG/DPAPI, ACLs, assinatura ou desinstalação.


## Identity algorithm compatibility — in progress
- NodeIdentityManager now supports the explicit algorithms Ed25519 and ECDSA-P256-SHA256, with algorithm-specific public-key/signature lengths recorded in metadata and returned in possession proofs.
- Added EphemeralP256KeyStore as a test-only WebCrypto provider. It creates non-extractable P-256 private CryptoKey objects; this is not a persistent or hardware-backed provider.
- Added lifecycle coverage for P-256 create/sign/verify/replay rejection/rotation and private-key non-exportability.
- This work enables native providers to use the algorithms exposed by common platform keystores without changing the neutral identity protocol. Native CNG/TPM, Keychain/Secure Enclave, Android Keystore, PKCS#11 and browser-persistent providers remain unimplemented.
- PR #42 foi validado no HEAD `650e63a417dfca36483d20bdbde2d945542ee1b2`: CI run `42384699834` passou em Windows e Linux com 150/150 testes em cada runner, incluindo prova P-256, rejeição de exportação da chave privada e proteção contra migração implícita de identidade Ed25519 legada; regressão visual run `42384699857` passou e produziu artifact `13578962189`. O PR foi squash-merged em `5212c3044bf890cc924180c6030012d55647d5f9`; CI pós-merge run `42384818786` e visual run `42384818767` passaram no mesmo SHA de main (artifact `13578524723`). Continuam pendentes providers persistentes/nativos e testes de persistência em reinício real.


## Windows CNG P-256 keystore — integrado, CI nativa validada
- Foi acrescentado WindowsCngP256KeyStore, ligado a um helper .NET nativo que usa Microsoft Software Key Storage Provider, chaves ECDSA P-256 persistentes e ExportPolicy.None.
- Os key handles incluem um hash do installation ID; a API rejeita assinatura/remoção fora do âmbito e responde como inexistente a consultas de outro installation ID.
- O provider declara persistent=true, protectionLevel=os-protected, hardwareBacked=false e privateKeyNonExportable=true. Não reivindica TPM, Secure Enclave ou proteção física.
- PR #44 integrada por squash em `6d9d8498a5e965e18eb6edf221bebb8b5f2bf8df`. HEAD final validado `e04c9a4a9e00a5d39b9c1aa982186403dfed1877`: CI run `42420915287` passou em Linux e Windows; no runner Windows o helper .NET foi publicado e a integração CNG real passou (persistência entre processos, assinatura/verificação, recusa de exportação privada, remoção e isolamento entre instalações). Regressão visual run `42420915296` passou no mesmo SHA. CI pós-merge `42421035235` e visual pós-merge `42421035019` passaram no commit main `6d9d8498a5e965e18eb6edf221bebb8b5f2bf8df`.
- A base SQLite de metadata/challenges continua injetada e gerida pelo host; este incremento não é instalador nem política de backup/ACL.


## Recuperação da bridge de adaptadores — PR em desenvolvimento
- Recuperados os invariantes úteis do antigo `feat/adapter-runtime-bridge` (7 commits exclusivos), sem copiar uma segunda classe paralela `AdapterRuntimeBridge`, porque `AdapterGateway` já ocupa esse papel no core atual.
- A subscrição começa antes do snapshot inicial; eventos precoces ficam numa fila limitada e só são aplicados depois do snapshot.
- A sessão de eventos fica vinculada ao `metadata.id` e a um único `sessionId`; lacunas de sequência, troca de sessão, overflow e eventos incrementais agent/task ainda não suportados fazem fail-closed.
- Falhas na obtenção do snapshot limpam a subscrição e desligam o adaptador. Desconexão explícita limpa sequência e identidade de sessão.
- Testes adicionados para lacunas, troca de sessão, eventos incrementais, eventos durante startup, overflow, cleanup e reconnect. CI/visual ainda pendentes no HEAD da PR.
- A bridge não autentica adaptadores, não implementa patches de agentes/tarefas e não envia comandos. O host deve autenticar/autorizar antes de fornecer o adaptador; capacidade inicial continua read-only.


### Windows identity runtime composition — PR #46 validada
- A factory `createWindowsNodeIdentityRuntime` compõe o CNG P-256 persistente, `SqliteNodeIdentityMetadataStore` e `SqliteNodeIdentityChallengeStore`; é exportada apenas por `windows.mjs`, mantendo o entrypoint genérico/browser-neutral sem dependências Node nativas.
- PR #46 validada no HEAD `77669de98b42bdc6bcf1d866797cc6ef1a066707`: CI run `42483528564` passou em Linux e Windows; o job Windows publicou o helper .NET e passou os testes explícitos de CNG e runtime identity (1/1 cada). A suite geral registou 157 pass, 0 fail e 2 skips antes desses testes nativos serem executados explicitamente com o helper configurado.
- Regressão visual run `42483528517` passou no mesmo HEAD, gerou seis capturas desktop/landscape/portrait com e sem chat (artifact `13618816020`) e reportou `browserErrors: []`. Inspeção manual das capturas não encontrou regressão; a vista geral portrait continua com o edifício pequeno, dívida visual anterior a esta alteração.
- O teste da factory cria identidade, prova posse, fecha/reabre SQLite, recria o manager, confirma a identidade, rejeita replay e revoga. A integração CNG já tinha validado persistência da chave entre processos helper na PR #44. Isto não equivale a reinício do processo host ou do sistema.
- O helper usa Microsoft Software KSP: proteção OS-level/software-backed, `hardwareBacked=false`; não é TPM.
- Continuam fora do âmbito desta PR: launcher/host desktop, instalador/desinstalador, ACLs e backup/restore do ficheiro SQLite, teste no PC físico e integração de adaptadores autenticados.


### Windows native host integration contract
- Added `docs/WINDOWS_NATIVE_RUNTIME_INTEGRATION.md` defining startup, reconciliation, health, lifecycle, ACL, helper trust, retention and explicit validation boundaries.
- Extended the Windows runtime integration test to cover key rotation, old-key deletion and persistence after reopening SQLite.
- A desktop host/installer is still not present; this document is a contract for future integration, not evidence of an installed product.


### Windows native host contract and rotation integration — PR #48 validated
- PR #48 final code HEAD `1b856195ada69de5fbb0ab64b7c82d736aafdacb`: CI run `42484745984` passou em Linux e Windows; o runner Windows publicou o helper .NET e executou a integração composta (1/1) com create/prove/rotate, remoção da chave anterior, fecho/reabertura SQLite, persistência da nova identidade, rejeição de replay, nova prova após restart do manager, revoke e reconciliação após reabertura.
- A suite geral registou 157 pass, 0 fail e 2 skips antes do teste Windows-only ser executado explicitamente com o helper configurado; o teste nativo explícito passou com 1 pass, 0 fail e 0 skips. O teste CNG separado também passou.
- Regressão visual run `42484745951` passou no mesmo HEAD, gerou seis capturas desktop/landscape/portrait com e sem chat (artifact `13618319943`) e reportou `browserErrors: []`.
- `docs/WINDOWS_NATIVE_RUNTIME_INTEGRATION.md` é um contrato para um futuro host, não implementação de launcher/installer. Continuam pendentes falhas de cleanup/recovery, ACLs reais, assinatura/trust do helper, upgrade/rollback, uninstall, backup/restore, restart do processo host/sistema e validação no PC físico.


### Windows cleanup failure/recovery — PR #50 validated
- PR #50 code HEAD `2d62835a4e2e58187205b523b4b4bb27feb21155`: CI run `42485145796` passou em Linux e Windows; no runner Windows, o teste composto executou 2 cenários (rotação/replay/revoke e recuperação de cleanup) com 2 pass, 0 fail, 0 skips. O teste CNG nativo separado passou 1/1.
- O novo cenário injeta falhas no limite do provider durante a remoção da chave antiga na rotação e durante revoke; depois fecha/reabre SQLite, cria runtime novo e usa o helper CNG real para reconciliar. A identidade fica ativa após recuperar a rotação; a revogação fica concluída após recuperar a remoção. Isto é fault injection do contrato do provider, não simulação de falha física do Windows, disco ou ACL.
- A suite geral registou 157 pass, 0 fail e 3 skips antes dos testes Windows-only serem executados explicitamente com o helper configurado. Regressão visual run `42485145823` passou no mesmo HEAD, seis capturas (artifact `13619182381`), `browserErrors: []`.
- Continuam pendentes host/launcher, instalador, ACL/assinatura reais, backup/restore, upgrade/uninstall, falhas físicas de armazenamento, restart do processo host/sistema e PC físico.

## Windows local host runtime — implementação inicial
- Adicionado `packages/windows-host`: composição local Windows-only, armazenamento SQLite local, instalação ID estável, lock de instância única, ACLs por SID, verificação Authenticode do helper CNG, reconciliação no arranque, health e encerramento limpo.
- CLI explícito: `health`, `create-identity`, `rotate-identity`, `revoke-identity`. O arranque nunca cria uma identidade automaticamente e não inicia listeners, descoberta, telemetria ou comandos remotos.
- Testes de host usam runtime/ACL/verificação de assinatura injetados e SQLite real; não são validação de ACLs, certificados ou instalação física.
- Limite de release: o helper CNG do CI ainda não tem assinatura de distribuição; o CLI rejeita corretamente helpers sem Authenticode válido. MSI/MSIX, assinatura de release, atualização/rollback, backup/restore e PC físico continuam pendentes.
- Requisito do host: Windows + Node.js 22.5+ (`node:sqlite`). O pacote não é importado pelo core genérico nem pela preview.

### Windows host — integração nativa de ACL/trust em CI
- Acrescentado teste Windows-only que executa `whoami`, `icacls` e icacls reais; verifica ACL efetiva do utilizador atual e SYSTEM na pasta de instalação, pasta de dados, installation metadata e SQLite.
- O teste separado usa `Get-AuthenticodeSignature` real e confirma rejeição de helper sem assinatura. O cenário de ACL injeta apenas a aceitação do helper para não depender de certificado de release.
- A validação está pendente até o runner Windows executar o novo HEAD. Não equivale a PC físico, assinatura de release ou instalador.

- Correção encontrada pela integração nativa: ACLs de diretório usam herança `(OI)(CI)F`; ACLs de ficheiros usam `F` direto. A regra anterior podia deixar ficheiros sem ACE efetiva. A nova execução Windows deve confirmar o SID do utilizador e SYSTEM em ambos.

### Windows host startup reconciliation
- O composition root executa `manager.reconcile()` no arranque e expõe `ready`; operações de identidade e CLI aguardam essa barreira.
- Se a recuperação de metadata/chaves falhar, create/rotate/revoke não são executados. O encerramento aguarda a reconciliação e fecha DB/lock mesmo em erro.
- Testes acrescentados para ordem reconcile-before-mutation e fail-closed em erro de reconciliação. CI pendente no HEAD desta PR.

- A barreira `ready` também bloqueia estados de reconciliação não finais (por exemplo `cleanup_pending`): health fica degraded, não expõe identidade possivelmente obsoleta e nenhuma mutação é executada.

### Portable Windows host bundle — em validação
- Criado builder que inclui Node.js 22, módulos scene-engine/windows-host e helper CNG.
- CI cria certificado Code Signing efémero, instala-o apenas nos stores do runner, assina o helper e executa o CLI portátil em processos separados para health, create, reopen, rotate e revoke.
- Este teste não equivale a certificado de distribuição nem a instalador MSI/MSIX. O workflow ainda tem de passar no HEAD final.
## Product requirements added — incident diagnosis, recovery and behavior-preserving adaptive rendering (2026-11-09)

### Required architecture (not yet claimed implemented)
- [ ] Add OfficeHealthRecoveryEngine to classify evidence across Office Kit runtime, adapter, transport/network and backend. Outcomes must distinguish confirmed, probable and indeterminate causes; do not blame a component from a timeout alone.
- [ ] Persist/export incident records with ID, timestamps, edition/version, adapter/backend, last confirmed communication, diagnostic checks, evidence, confidence, impact, recovery attempts, duration and final outcome. Redact credentials, tokens, secret headers and sensitive payloads.
- [ ] Add bounded safe recovery: validate local configuration; rediscover only authorized/configured endpoints; verify endpoint/port; restart local adapter only when safe; renew sessions through the host provider; reconnect and require a fresh consistent snapshot before declaring healthy.
- [ ] Never alter credentials, bypass authentication, write to external backends or restart external services without explicit authorization.
- [ ] Add SocialSimulationEngine with variable pseudo-random activities, durations, routes and avatar interactions. It must run without a backend and clearly label all activity as simulated.
- [ ] On loss of a previously working backend, preserve the incident and mark real tasks interrupted/unknown; social animation may continue but must not imply real task progress/completion.
- [ ] Distinguish backend absent/not configured (offline social mode) from configured backend unhealthy (infirmary/diagnostic mode).
- [ ] Add BackendActivityEngine and OfficeStateManager arbitration. Real work/progress bars require fresh backend evidence; never invent task progress.
- [ ] Add AdaptiveRenderingEngine with multiple renderers (advanced 3D, low-poly, pixel, minimal/retro) over the same behavior/scene model. Hardware reduction changes rendering fidelity/cost, not available social activities or interaction semantics.
- [ ] Decouple simulation clock from renderer FPS. Adapt shadows, lighting, textures, polygons/LOD, pixel ratio and render cadence with hysteresis; support automatic and manual profiles.
- [ ] Detect/reassess CPU, available RAM, GPU/VRAM and graphics API, OS, storage, display resolution and measured frame time. Resource profiles must never hard-cap product editions/features.
- [ ] Keep renderer and backend resource budgets separate.
- [ ] Add tests for simulated-vs-real state leakage, random scheduling determinism under seeded QA, endpoint/adapter/backend fault attribution, redaction, bounded recovery, offline operation, renderer equivalence and low-resource behavior.

The 2-core/approximately 3-GB Windows PC is a validation target only, not a product support ceiling. The physical test matrix remains Universal offline, DGM-MAT read-only, VST read-only and standalone office without backend. No physical installation is authorized until the portable runtime/installer gate is complete.
### Initial code slice on active PR #55 branch — awaiting final CI
- Added packages/scene-engine/src/social-simulation.mjs: deterministic-seed-capable local behavior engine with weighted pseudo-random activity selection, variable durations, location changes, peer interactions, explicit simulated authority and host-driven clock. Tests cover offline labeling, reproducibility, activity changes, repetition, enable/disable and invalid input.
- Added packages/scene-engine/src/office-health.mjs: host-injected layered diagnostic probes for Office Kit runtime, adapter, transport and backend; evidence classification; secret redaction; incident-store contract; local-only bounded recovery scopes; fresh/consistent snapshot verification; recovery history. The included InMemoryIncidentStore is a test/reference implementation, not durable production persistence. Real probes, SQLite persistence, support export integration and actual host recovery actions remain pending.
- Added packages/scene-engine/src/office-state-manager.mjs: explicit offline-social, synchronizing, infirmary and verified-live arbitration. Simulated activity never carries backend tasks/progress; real progress requires a verified live snapshot and a valid backend-supplied percentage.
- Added packages/scene-engine/src/resource-policy.mjs: host-supplied hardware capability normalization, automatic/manual renderer policy, independent renderer budget, protected backend execution policy and degradation/recovery hysteresis. This is a policy engine; OS/GPU/VRAM detection and integration into actual renderer/installer remain pending.
- Added unit tests for all four modules and included the modules in public scene-engine exports and syntax checks.
- These source additions are not yet marked production-ready. Final Linux/Windows CI and visual regression must pass on the exact final PR HEAD. No physical-PC validation has occurred.
### Persistent diagnostics increment — PR #55 branch
- Added `SqliteOfficeIncidentStore`, installation-scoped with append/get/list/update/export, corruption checks, bounded listing, duplicate protection and secret-field/value redaction.
- Windows host now composes the SQLite incident store over its existing host-owned database and exposes `createDiagnostics({ probes, recoveryActions, clock })`; the caller supplies explicitly authorized probes and local recovery actions.
- Added a Windows host integration test proving an incident survives host close/reopen.
- This establishes durable local incident history but does not yet ship real OS/renderer/adapter/transport/backend probes. Cause attribution remains evidence-based and may be indeterminate; no automatic backend restart/write is permitted.
- Windows CI certificate trust uses explicit `certutil` CurrentUser store operations rather than certificate-provider import cmdlets. The first run after this change still timed out on the initial Root-store add, before signing or host execution; therefore the earlier change did not resolve the runner hang. The follow-up adds certutil silent mode and bounded stdout/stderr capture; its CI result is pending.
### Hardware detection and host resource policy — initial host integration
- Added packages/windows-host/src/hardware-capabilities.mjs to detect OS/release, architecture, CPU model/core count, total/available RAM and free storage.
- GPU name/dedicated VRAM/graphics API and display dimensions are optional platform providers. Unknown values remain null; adapter-reported memory is not mislabeled as dedicated VRAM.
- Windows host now computes the initial adaptive resource policy, exposes hardware facts in health, supports runtime refresh and validated manual profile/renderer overrides.
- Renderer profile is separate from backend execution; social activity semantics remain full at every renderer tier.
- This is the initial detection and policy composition. GPU/display platform probes, automatic periodic refresh, persistence of user overrides and actual renderer application remain pending.
### Diagnostic safety hardening
- Diagnostic probes, local recovery actions and fresh-snapshot verification now have bounded deadlines and receive AbortSignals.
- Timeout or inconclusive evidence remains indeterminate; backend restart/write operations remain outside automatic recovery.
- Windows portable E2E now invokes the actual .cmd launcher directly via cmd.exe, avoiding a nested PowerShell wrapper.
### Social simulation connected to the browser office preview
- The preview now instantiates the SocialSimulationEngine from the generic scene-engine instead of selecting a fixed activity from the legacy demo helper.
- Agent activity/location/peer state is retained between UI updates; the preview updates only when an agent's social state changes, so CSS movement is not restarted on every timer tick.
- Added distinct low-cost activity animations and visual cues for walking, conversation, greeting, computer work, whiteboard use, coffee and smoke breaks.
- Offline banner explicitly says there is no backend and all movement is simulated. Economy quality no longer disables avatar animation; it removes effects while preserving social motion.
- The preview uses a fixed QA seed for repeatable visual regression. Production runtime must use a non-fixed seed.
- This connects the social model to the browser preview, not yet to a packaged native renderer or real desktop host UI.
### Preview social regression coverage
- Updated preview contract tests for the explicit OFFLINE banner and added checks that the preview uses the local social simulation engine, updates activity without rebuilding the scene, displays work/coffee/conversation states, and preserves movement in economy quality.
- The prior CI failure on HEAD 7d0025e was a stale text assertion expecting the old "estado não verificado" label; the new assertion matches the explicit OFFLINE wording. The final branch HEAD includes the corrected test.
### Hardware capability naming correction
- The Node OS API reports logical processor count, not physical CPU cores. The detector now records this fact as cpuThreads; the resource policy accepts cpuThreads and retains cpuCores only for host providers that can genuinely report physical cores.
### Windows bundle E2E process isolation
- The portable bundle test now redirects each launcher invocation to isolated output files instead of inherited stdout/stderr pipes. This avoids a child process keeping redirected pipe handles open and blocking PowerShell's asynchronous output drain.
- Per-command timeout is 45 seconds; timeout cleanup terminates the process tree and includes captured stdout/stderr in the failure.
- The final Windows E2E run with this process/output isolation is pending.

### Windows certificate-store CI follow-up — 2026-11-10
- The exact failing job on PR #55 HEAD `0e9dd8e46c9ddf3404eb9fc16b942b1e855a315b` completed the full 214-test suite (211 pass, 0 fail, 3 skip), native CNG integration (1/1), persistent identity integration (2/2), and bundle build. The portable E2E then timed out after 20 seconds at `certutil -f -user -addstore Root`; signing and the portable host lifecycle were not reached.
- Updated `test-host-bundle.ps1` to pass certutil's documented `-silent` flag for ephemeral CurrentUser trust operations and cleanup, and to capture bounded native stdout/stderr. This is a diagnostic/fix attempt, not a validated resolution; rerun on the new HEAD is required.

### Windows certificate trust API correction — 2026-11-10
- The rerun on HEAD `b33425c9ef617942b120954c8c8375880f4fe9ba` completed Linux CI and visual regression successfully; Windows failed immediately because this runner's `certutil -addstore` does not accept `-Silent` (exit 1). This disproves the previous silent-flag attempt; no host lifecycle commands ran.
- A second attempt using the .NET `X509Store` API also timed out after 20 seconds while opening/adding to CurrentUser Root. No signing or host lifecycle commands ran. The CI design is now changed: do not mutate Root/TrustedPublisher stores; leave the ephemeral code-signing cert untrusted, assert the production launcher rejects it, and use a test-only verifier that requires Authenticode `NotTrusted` plus the exact ephemeral signer thumbprint to exercise the portable runtime. This validates signature integrity/pinning and real CNG/SQLite lifecycle, not trusted-chain acceptance. New CI is pending.

### Portable bundle trust boundary — revised CI strategy — 2026-11-10
- GitHub-hosted Windows runner timed out on both `certutil -addstore Root` and .NET `X509Store` CurrentUser Root mutation. The test no longer writes Root or TrustedPublisher stores.
- The production launcher is now expected to reject the untrusted ephemeral test signer. A separate test-only runner accepts only a cryptographically intact Authenticode signature with the exact ephemeral thumbprint and `NotTrusted` chain status, then exercises the bundled Node runtime, SQLite, Windows CNG create/reopen/rotate/revoke across fresh processes.
- This is not a positive trusted-publisher integration test. Acceptance of a real trusted release signer remains a physical Windows/release validation gate. CI on the updated HEAD is pending.

### Universal Windows bundle isolation and Authenticode CI — 2026-11-10
- The Universal portable bundle builder now stages an explicit allowlist: nine backend-neutral scene-engine modules and three Windows-host modules. It does not copy `scene-engine/src/index.mjs`, DGM-MAT adapter/session modules or VST modules. The manifest records the allowlist and explicitly excludes DGM-MAT/VST.
- The bundle E2E now compares the actual staged file set with that allowlist before executing any host command. This closes the DGM/VST source leakage in this specific portable Windows bundle; the generic scene-engine entrypoint and npm edition artifacts remain tracked in issue #56.
- The previous CI run failed during signing because the child Windows PowerShell process lacked the Cert: provider drive. The current attempt explicitly imports Microsoft.PowerShell.Security and retrieves the ephemeral signing certificate from CurrentUser/My through a read-only .NET X509Store. CI on the resulting HEAD is pending. The production launcher must still reject the untrusted CI signer; the test-only verifier is restricted to NotTrusted plus the exact ephemeral thumbprint.
### Windows portable bundle — correção do parser PowerShell
- A execução Windows mais recente tinha passado os 214 testes da suite (211 pass, 0 fail, 3 skips), CNG nativo, runtime de identidade e build do bundle, mas o E2E parou antes da assinatura/execução do host devido a um parêntese em falta na validação do manifesto.
- Corrigida a expressão no script E2E. No HEAD `60eb648fd7fcaf381039e7805c193ac6474c87f7`, Linux CI está verde; Windows E2E e regressão visual continuam pendentes. Isto ainda não é evidência de bundle E2E aprovado.
- O workflow Windows valida agora a sintaxe dos scripts PowerShell de build e E2E antes dos passos nativos mais demorados. Isto antecipa erros de parser; não substitui o teste do bundle.

### Edition artifact isolation — PR #56 branch, awaiting CI
- The generic packages/scene-engine/src/index.mjs no longer re-exports DGM-MAT modules. DGM-MAT exports live in the dedicated packages/scene-engine/src/dgmat.mjs entrypoint.
- scripts/build-edition.mjs stages explicit per-edition source allowlists. Universal excludes DGM-MAT/VST modules; DGM-MAT includes only its own adapter/session modules; VST includes its separate VST read-only adapter/host.
- VST product metadata no longer claims a vazao-sovereign-trader adapter exists. Its adapter allowlist is empty and status is not_implemented.
- Root package engine floor and all three manual edition workflows now use Node.js 22.5+ / Node 22, matching the host's node:sqlite requirement. The manifest documents that node:sqlite remains experimental on Node 22.
- New artifact tests inspect the actual .tgz contents for all three editions, checking both required and forbidden modules. CI on the branch is pending; this is not yet a merged/released package.

### SQLite incident concurrency — PR #60
- SQLite incident append/update now requires an immediate transaction provider and uses BEGIN IMMEDIATE for atomic read/modify/write.
- Added monotonic per-incident revision, compare-and-set update predicate, reserved-field rejection and legacy schema migration to revision 1.
- Added real node:sqlite migration and two-process contention tests.
- This is concurrency consistency, not tamper evidence. Append-only journal, keystore-backed MAC/signature chain, chain verification, crash/power-loss recovery and owner-consent support export remain pending.

### Connection supervisor — PR #61 merged (2026-11-10)
- Squash-merged as `43adb778b8e03d85c1766f5f1bc68ca15ecea027` after Linux CI, Windows CI and browser visual regression passed on exact HEAD `ded5a449b452fdf56048ff547279fe3b06ddda23`.
- Added an event-driven supervisor that records only a confirmed live-to-unhealthy transition and does not mislabel startup failures as backend outages.
- Serialized observations to prevent fast recovery racing ahead of incident persistence; incident identity is assigned only after append succeeds.
- Diagnostic codes reject opaque/secret-shaped values. Repeated state events are coalesced into one outage; recovery requires passing probes plus a fresh authoritative live snapshot.
- CI used fake/injected probes for supervisor lifecycle. This is not proof of real DGM-MAT/VST adapter integration or physical-PC validation.

## DGM-MAT adapter and session lifecycle hardening — branch feat/dgmat-session-hardening (2026-11-10)
- Changed the DGM-MAT adapter allowlist to authenticated loopback `GET /runtime/state` only. The source `timestamp` is treated as last state mutation, not heartbeat/snapshot generation; mutation age is diagnostic only and the adapter remains `synchronizing` / unverified.
- Added one request deadline covering access-token acquisition, fetch and response-body parsing. Hanging injected token providers and stalled response bodies are bounded.
- Provider/fetch errors are normalized to safe codes; 401/403 awaits bounded async token invalidation. Secret-shaped status values are not copied into snapshots.
- Each successful connection gets a fresh UUID session ID. A generation fence rejects late polling results from a disconnected/replaced session.
- Added unit/fake tests for deadline boundaries, cancellation, safe error events, timestamp semantics, session rotation and late-poll suppression. CI has not yet run on the final branch HEAD.
- The local session provider now bounds the complete bootstrap credential -> loopback POST -> response-body exchange with one deadline and supports caller cancellation.
- PR #72 later integrated the dedicated Windows CNG bootstrap vault and DGM-MAT-only host composition. Live contract tests against a running DGM-MAT instance and physical-PC validation remain pending; node-identity keys remain separate.

## Connection supervisor — validation and merge (2026-11-10)
- [x] PR #61 merged into main; merge commit `43adb778b8e03d85c1766f5f1bc68ca15ecea027`.
- [x] Final PR HEAD `ded5a449b452fdf56048ff547279fe3b06ddda23`: Linux CI passed.
- [x] Same final HEAD: Windows CI passed, including CNG host publication, persistence/isolation, persistent node identity and portable host E2E.
- [x] Same final HEAD: browser visual regression passed.
- [x] Supervisor detects only verified live-to-unhealthy transitions; startup failures remain distinct.
- [x] One incident per outage; recovery requires passing probes and a fresh authoritative live snapshot.
- [ ] Integrate supervisor into the installed host lifecycle and validate against real DGM-MAT/VST adapters.
- [ ] Physical PC validation remains outstanding. CI and browser rendering do not replace installation tests.


## Host-managed connection supervision — PR em desenvolvimento (2026-11-10)
- [x] Adicionar composição host-managed de AdapterGateway + OfficeConnectionSupervisor + SQLite persistente.
- [x] Exigir adapter explicitamente selecionado e probes read-only explícitos.
- [x] Supervisionar eventos intermédios de sessão, não apenas o estado final de connect.
- [x] Encerrar gateways geridos antes de fechar SQLite.
- [ ] Validar Linux/Windows CI e regressão visual no HEAD final.
- [ ] Exercitar adapters reais DGM-MAT/VST; GenericDemoAdapter é apenas teste de contrato.
- [ ] Validar instalação física e comportamento de recuperação no PC do utilizador.

- [x] Corrigir a allowlist do bundle Windows para incluir as dependências transitivas do AdapterGateway (`adapter-gateway`, `runtime-session`, `runtime-state`, `adapter-contract`) e validar a lista no teste independente.
- [ ] Reexecutar Linux, Windows e regressão visual no mesmo HEAD final; a execução anterior falhou no E2E Windows por módulo ausente no bundle, embora os testes de identidade/CNG tenham passado.


## Installation lifecycle controller — PR em desenvolvimento (2026-11-11)
- Implementado coordenador serializado para install/start/stop/restart/upgrade/rollback/uninstall com driver de plataforma e store injetados.
- Instalação e arranque só são confirmados após health `ready`; falhas ficam `degraded`.
- Upgrade cria backup antes de ativar; falha tenta restaurar versão anterior e retomar o runtime.
- Uninstall retém dados por omissão; apagar dados exige `retainData: false` explícito e só ocorre depois de remover runtime.
- Testes adicionados para transições, persistência/reabertura, concorrência, falha de health, rollback e retenção de dados. CI ainda não executado no HEAD final.
- Limite: não há driver Windows real, serviço Windows, MSI/MSIX, assinatura de distribuição ou validação física. Não declarar instalador pronto.


## SQLite lifecycle state store — PR em desenvolvimento (2026-11-11)
- Implementado `SqliteInstallationLifecycleStore` com isolamento por installation ID, JSON validado e escrita transacional `BEGIN IMMEDIATE/COMMIT`.
- Integrado na composição Windows host e exposto como `installationLifecycleStore`, partilhando a base de dados com o host.
- Testes cobrem round-trip/reabertura, isolamento entre instalações, argumentos inválidos, JSON corrompido e commit.
- O host usa WAL e `synchronous=FULL`; isto protege transações SQLite, mas não substitui backup de binários/pacotes nem recovery do driver de plataforma.
- CI ainda pendente; sem driver de serviço Windows/Linux ou instalador MSI/MSIX nesta etapa.


### Correção do bundle Windows — PR #66 (2026-11-11)
- O E2E Windows no HEAD anterior falhou porque `index.mjs` passou a importar `sqlite-installation-lifecycle-store.mjs`, mas o builder do bundle portátil não incluía esse módulo.
- A allowlist explícita do builder e a allowlist independente do teste foram atualizadas para incluir o store; o manifesto deriva a lista do builder e o E2E compara os ficheiros efetivamente copiados.
- O erro anterior impediu a validação do host portátil; não foi uma falha de SQLite/CNG. A correção ainda exige nova execução Linux, Windows E2E e visual regression no mesmo HEAD.
- Sem alteração dos backends DGM-MAT/VST; nenhum teste físico foi executado.


### Recuperação de ciclo de vida interrompido — PR em desenvolvimento (2026-11-11)
- O coordenador persiste checkpoints antes/depois de staging, instalação, paragem, backup, ativação, arranque e desinstalação; o registo SQLite conserva o journal dentro do JSON da instalação.
- `initialize()` deteta uma operação pendente e expõe `recoveryRequired: true`; não executa operações de plataforma automaticamente no arranque.
- `recover()` permite limpar uma instalação interrompida preservando dados e reverter uma atualização quando existe checkpoint de backup concluído. A recuperação valida health antes de confirmar o estado.
- Se o backup foi interrompido durante a chamada, ou se uma desinstalação/rollback/transição de serviço foi interrompida, o coordenador falha fechado e exige intervenção do operador. Não repete remoção de dados nem presume o estado do serviço.
- A recuperação usa driver injetado e testes simulados; não prova um driver Windows/Linux real, MSI/MSIX, serviço do sistema ou PC físico.

- Correção pré-CI: checkpoints de instalação mantêm `state: absent` com `version: null`; a versão-alvo fica no campo `targetVersion` do journal, preservando a validação do estado ausente.
- Correção do teste de recuperação: o fixture de instalação interrompida representa corretamente `state: absent` com `version: null` e guarda a versão pretendida em `targetVersion`, em linha com o contrato do registo.


### Composição do ciclo de vida no Windows host — integrado em main (2026-11-11)
- O host expõe `createInstallationLifecycleRuntime({ driver, clock })`, ligando o coordenador ao store SQLite da própria instalação.
- Teste de integração de composição cobre initialize/install/start, fecho do host e recuperação do estado após reabertura da base SQLite.
- O driver continua simulado/injetado; ainda não existe gestão real de serviços/processos Windows, instalador MSI/MSIX, assinatura de release ou validação física.


### Isolamento do lifecycle por instalação e higiene de testes — PR em desenvolvimento (2026-11-11)
- O facade do Windows host valida o `installationId` recebido em `install()` antes de qualquer checkpoint ou chamada ao driver; instalações cruzadas são recusadas sem efeitos laterais.
- O teste de composição confirma que uma identidade diferente é rejeitada antes de `stage/install` e fecha sempre o host reaberto no bloco `finally`.
- A alteração protege a fronteira do host, mas não substitui autenticação/autorização do utilizador nem um driver de sistema operativo.


### DGM-MAT Windows bootstrap vault and edition-isolated composition — integrado (PR #72, 2026-11-11)

- PR #72 squash-merged em `2395a8a841d8a0a29cc3d67a0e76eb352921f40f`; HEAD final `a616e902f8cf7fdbecbb1f5cd0a3e7a60cafc708`. CI #493 e visual #413 passaram nesse SHA.
- `WindowsCngSecretVault` guarda envelopes AES-256-GCM em SQLite e protege chaves de dados com RSA não exportável no Windows CNG Software KSP; a chave é separada da identidade ECDSA do nó.
- `createWindowsDgmMatHost` e o fluxo bootstrap são exclusivos da edição DGM-MAT. Universal/VST recebem apenas a primitiva genérica do vault, sem rotas nem semântica de credenciais DGM.
- O job Windows executou integração CNG nativa, persistência/isolation, bootstrap secret vault e bundle portátil E2E. Os testes fake/unitários não são contados como evidência nativa.
- Consentimento explícito para provisionar/remover; conexão manual; adapter GET-only/read-only; estado backend `unverified`.
- Pendentes: DGM-MAT live E2E, PC físico, backup/restore e recuperação de perda do perfil CNG. SQLite isolada não é backup suficiente.

### Keystore-backed incident journal MAC — integrado em main (PR #73, 2026-11-12)

- PR #73 squash-merged em `e8bc303096f26b437d13b7fa820443427c72596e`; HEAD final `7b390080645f910cf394ba9c10e83a2f81c8078c`; CI #502 e visual #422 passaram nesse mesmo HEAD.
- HMAC-SHA-256 por evento, com key ID, encadeamento e verificação fail-closed antes de leitura/exportação.
- Windows host obtém a chave de 256 bits no CNG Software KSP, namespace `incident.journal`; o CI Windows validou persistência entre processos/aberturas do host e ausência de substituição silenciosa da chave.
- Limite: chave user-profile-scoped; sem âncora externa anti-rollback, power-loss físico ou recuperação cross-profile. Não declarar resistência absoluta.

### Versioned incident journal MAC keyring — integrado (PR #75, 2026-11-12)

- PR #75 squash-merged em `99ecc7048ae235e89a6fa18fa62eb66f1f7a63ab`; HEAD final `2444e1f0af660cc46a12b43669a3b058c221b256`; CI #506 e visual #426 passaram nesse HEAD.
- A store aceita keyring limitado com IDs únicos e active key explícita; verifica MACs históricos com o provider indicado em cada linha e assina novos eventos com a chave ativa.
- Preserva MACs históricos e falha fechada para chave histórica ausente, cadeia parcial e configuração inválida.
- Não inclui provisioning/rotação CNG pelo host, consentimento do proprietário, eliminação/retirada de chaves ou recuperação; trata-se da fundação de armazenamento, não do workflow completo de rotação.

### Bloqueios de produção ainda abertos

- Resolver a maturidade/versão suportada de `node:sqlite` e alinhar engines, CI e bundle. PR #77 em validação adiciona CI Node 22 + 26.13.1 em Linux/Windows e move regressão visual/builds manuais para Node 26.13.1; o engine floor permanece `>=22.5.0`. `node:sqlite` continua Stability 1.2 — Release Candidate nos docs Node 26 e Experimental no Node 22; não declarar o runtime final escolhido até os checks passarem no mesmo HEAD.
- Implementar rotação CNG gerida pelo host, recuperação autorizada e política de retenção das chaves antigas.
- Adicionar âncora monotónica externa e testes de rollback/power-loss em hardware físico.
- Implementar keystores/hosts Linux, macOS e Android.
- Validar DGM-MAT live e VST live, instaladores reais, assinatura, backup/restore e ciclo completo de atualização/desinstalação.



## VST read-only adapter preview — implementation increment (2026-11-12)

- Added a VST-only adapter entrypoint and Windows host composition; the generic scene-engine entrypoint remains backend-neutral.
- The adapter uses authenticated loopback `GET /observer/summary` plus fixed GET-only cockpit routes `/health`, `/status`, `/learning-memory/health`, `/learning-memory/runtime`, `/diagnostics`, `/market-data-health`, `/venue-health`, `/evidence-scorecard`, `/evidence-ledger/audit`, `/paper-collector/resources`, `/research`, and `/human-interaction/pending`; redirects and remote endpoints remain disabled.
- The VST control token is memory-only for the active owner-approved session; disconnect, authentication rejection and close clear the in-memory reference. It is never persisted in the CNG vault.
- Snapshots accept observer data only when the response envelope has `ok === true`, then copy bounded fields. Failed envelopes suppress supplied status/count/health values and remain synchronizing. Agent/task arrays remain empty; observer publication time is not treated as engine readiness. Stale/future/missing timestamps do not become authoritative.
- `REAL` mode is reported as configuration only. No command capability, risk-bearing action or execution authorization is exposed.
- Disconnect and superseding connection attempts abort the active token-provider/fetch signal; each connection has a fresh session UUID and bounded request deadline.
- Unit/fake tests cover route restrictions, authentication, normalization, freshness, deadlines, cancellation, reconnect generation and secret redaction. Edition artifact tests inspect actual tarball contents for isolation.
- Historical CI #43230962819 validated the retired CNG-persisted VST token design. Current acceptance must instead use the memory-only session-token tests and exact PR HEAD checks. Remaining gates: live E2E against a real VST instance, full signed host lifecycle, physical-PC provisioning/reconnect/restart, and production installer/signing.



## SQLite monotonic checkpoint journal — PR #84 integrada (2026-11-13)

- PR #84 squash-merged em `0163babd2ad2524dc1d82fe3f45e1c016070d6ee`.
- HEAD final da PR: `c2598283cbe99f0d96c694f5e2f07419ce9181bd`.
- CI #554 (`43433248846`) passou em Linux e Windows, Node 22 e Node 26.13.1; o runner Windows executou os testes nativos CNG e o bundle portátil E2E.
- Regressão visual #474 (`43433249070`) passou com Chromium no mesmo HEAD.
- `SqliteMonotonicCheckpointJournal` persiste checkpoint metadata e prepare records em transações SQLite `BEGIN IMMEDIATE`, com reabertura e finalização idempotente.
- Limitação: não acrescenta ainda o evento/MAC ao journal de incidentes. O lock e anchor dos testes são fixtures; não existe provider TPM nem prova de rollback/power-loss físico.
- PR #85 em desenvolvimento: lock assíncrono partilhado entre writes do incident store e operações de checkpoint, host singleton Windows e teste de exclusão entre processos. A validação ainda está pendente.
- Próximos gates: integração transacional com evento/MAC real, lock de produção para todos os writers suportados, provider TPM 2.0, fault injection e validação física.


## Windows host lock stale-recovery hardening — PR #85

- [x] Identify a stale-lock reclamation race: two contenders could both read the same dead owner, then one could remove the lock file created by the other between stale-check and removal.
- [x] Serialize stale reclamation through an exclusive host.lock.recovery file; re-read the original lock and re-probe the owner while holding the gate.
- [x] Fail closed when a recovery gate already exists; do not automatically steal an ambiguous gate.
- [x] Add tests for stale-lock recovery, an existing recovery gate, owner recheck and replacement-safe release.
- [ ] Re-run Linux/Windows Node 22 and Node 26.13.1 CI, native Windows CNG/bundle E2E and visual regression on the final PR HEAD.
- [ ] Validate stale-lock recovery and interrupted-recovery handling on a physical Windows installation.

The new gate is a safety mechanism, not proof of arbitrary-process SQLite locking. A crash while the recovery gate is held can require operator inspection/removal after confirming that no host/recovery process remains.

## Current security/storage increment — 2026-11-13

- **PR #85 merged:** `988c78f7e876f862356f657285b5938bad1ceabb`; final PR HEAD `8700f3e27862387eaf0d4bb96989136d82cd9cfa`. CI #559 (run ID `43439223212`) and Chromium visual #479 (run ID `43439223186`) passed on that same final PR HEAD.
- Windows host lock stale-owner recovery now uses an exclusive sibling recovery gate and rechecks owner state while holding it. A stale recovery gate is deliberately not auto-removed after a crash. The mechanism protects the supported Office Kit host boundary, not arbitrary direct SQLite writers.
- **PR #86 merged:** `feat/security: bind incident events to monotonic checkpoints`. It added a synchronous prepared-payload applier so incident snapshot/event/HMAC/chain-head rows and checkpoint metadata are committed in one SQLite finalization transaction.
- PR #86 tests use real temporary SQLite files with WAL, `synchronous=FULL`, `BEGIN IMMEDIATE` and reopen-based recovery. The anchor is a test-only fake; no TPM/hardware-backed anchor has been implemented or validated.
- With the Windows host's incident-payload applier configured, the journal rejects sequence advancement without the recognized incident append payload and fails closed if the persisted prepare payload is removed before finalization. A generic journal without that applier remains metadata-only and does not anchor incident events.
- **At the time PR #86 was integrated:** a production TPM 2.0 provider, host-wide anchored mutation facade, live Windows TPM integration, power-loss/filesystem durability, backup/restore and physical-PC testing were still outstanding. PR #90 subsequently completed the public Windows host write-path integration; the TPM and physical-validation gates remain open.
- **PR #86 merged:** `edb7bd3c79051078141d54424bfcaccf249156c5`; final PR HEAD `8a98567d53e8f65ce351745047c46da18b691c11`. CI #571 and Chromium visual #491 passed on the same HEAD. Windows Node 22/26 jobs passed native CNG, DGM/VST vault integration, CNG incident journal restart and portable bundle E2E; Linux Node 22/26 passed. Initial CI #567 exposed an over-broad guard; the final code scopes it to journals configured with the incident applier and includes regressions.

## Current security/storage increment — 2026-11-13 (anchored writer core)

- Added `MonotonicIncidentWriter` in the generic scene-engine core. Its `append()` and `update()` methods call the monotonic checkpoint coordinator and return only after the final checkpoint is confirmed.
- Added prepared update payloads bound to the previous incident revision and SHA-256 digest of the predecessor snapshot. The applier rejects stale predecessor state before changing the incident snapshot.
- Extended the SQLite checkpoint journal to recognize both append and update payloads, require a single-sequence advance, and dispatch synchronous payload application inside the same SQLite finalization transaction.
- Updated the Windows host payload dispatcher to handle both mutation types. At the time of this core increment, the writer had not yet been installed as the public host facade; the follow-up branch dated 2026-11-14 adds that integration and remains subject to CI/visual validation.
- Added tests for create + update through a coordinator, unsupported-anchor fail-closed behavior, and predecessor-digest mismatch. Tests use real SQLite files/WAL when `node:sqlite` is available, but a fake anchor; this is not TPM evidence.
- PR #89 merged the generic append/update writer after CI and visual passed on final PR HEAD `b6c35155a68c3640030b255d937c5efe2bc89d51` (CI `43451943848`, visual `43451943880`). PR #90 integrated the writer as the Windows host facade. PR #91 then added real child-process termination tests before anchor advancement and after anchor advancement/before SQLite finalization. PR #91 squash merge is `419b45d4294509f1147b2d17375147cd15d1c0c9`; final PR HEAD `16256d4d6c01b0f652dd9694405a2d2cac23e944` passed CI `43601453827` and visual `43601453873`, with post-merge CI `43601790771` and visual `43601790788` passing on main. The file-backed anchor is test-only; TPM 2.0 and physical power-loss/backup-restore validation remain open. No anti-rollback production claim is made.


## 2026-11-14 — Windows host incident mutation facade (PR #90 merged)

- PR #90 was squash-merged as `009766a1aac5c237dc0720294c43c6aa18141f84` from final PR HEAD `f8771a29b9873e0e61b3701dd5931787abd52e4c`.
- CI run `43599933818` and Chromium visual run `43599933838` both passed on that exact PR HEAD. Post-merge CI run `43600154571` and visual run `43600154514` passed on the main merge commit.
- The Windows host exposes only a restricted incident-store facade. Public `append()` and `update()` route through `MonotonicIncidentWriter`; the raw store, prepare methods and checkpoint journal are not returned to callers.
- Office Health diagnostics use the same facade. Incident MAC-key rotation shares the monotonic journal exclusive lock.
- PR #95 supersedes the earlier blanket fail-closed behavior: a fresh never-protected installation may write in `authenticated_only` when the provider explicitly reports `unsupported`, no prepare is pending, local generation is zero and the HMAC chain verifies. The host reports `rollbackProtection=unsupported` and `hardwareBacked=false`. Previously protected or ambiguous states remain fail-closed.
- Startup compares a protected checkpoint with the keyed SQLite event-chain sequence/hash/MAC. A mismatch blocks startup/recovery rather than silently mixing histories.
- The authenticated-only-specific regression uses real SQLite/WAL with a test fake secret vault and unsupported anchor; it does not prove TPM or native CNG behavior for that scenario. Separate Windows CI CNG integration steps passed. No production TPM provider or anti-rollback guarantee exists.
- No native Windows TPM 2.0 provider, physical TPM validation, power-loss proof, or physical-PC validation is claimed. The merge completes host write-path integration, not production anti-rollback readiness.
- The portable Universal Windows bundle includes the generic monotonic anchor contract, coordinator and writer modules. DGM-MAT/VST-specific adapters remain excluded from the Universal bundle. CI bundle E2E passed on the post-merge main commit.

## Current next gates

1. Implement a consented Windows TPM 2.0 provider with durable identity, clear/reprovision detection and verifiable atomic compare-and-advance; do not substitute CNG Software KSP or a fake.
2. Add process-kill fault injection at prepare/anchor/finalize boundaries, then multi-process contention and physical power-loss/backup/restore validation.
3. Keep writes fail-closed until the provider is trusted and physically validated.
4. Implement equivalent providers for Linux, macOS and Android before enabling protected writes on those platforms.


## 2026-11-14 — process termination recovery (PR #91 merged)

- PR #91 squash merge: `419b45d4294509f1147b2d17375147cd15d1c0c9`; final PR HEAD: `16256d4d6c01b0f652dd9694405a2d2cac23e944`.
- Pre-merge CI `43601453827` and Chromium visual `43601453873` passed on the same PR HEAD. Post-merge CI `43601790771` and visual `43601790788` passed on the main merge commit.
- CI matrix passed on Linux/Windows with Node 22 and Node 26.13.1. Both new process-termination scenarios passed in all four matrix jobs.
- Scenario A kills the child after the durable SQLite prepare and before anchor advancement; recovery discards the prepare and leaves event count/checkpoint unchanged.
- Scenario B kills the child after the test anchor advances and before SQLite finalization; recovery finalizes the incident event and checkpoint.
- The tests use real SQLite/WAL with `synchronous=FULL`; the anchor is a test-only file-backed fake. This is process-crash recovery evidence, not TPM, hardware-backed, power-loss or physical-PC evidence.
- Next gates: native TPM 2.0 provider, power-loss, backup/restore and physical TPM validation. The supported host-process contention test is recorded below.


## 2026-11-14 — monotonic writer host-process contention (CI and visual validated)

- Added `packages/windows-host/test/monotonic-writer-process-lock.test.mjs` to exercise the supported single-host writer boundary across independent Node processes.
- The first process acquires the real host singleton lock, opens a real SQLite/WAL database with `synchronous=FULL`, and commits one incident through `MonotonicIncidentWriter`. A second process attempts to acquire the same host lock while the first writer remains alive and must fail with `windows_host_already_running` before entering the writer boundary.
- After the first process exits, the test reopens the SQLite database and verifies one authenticated incident event, checkpoint sequence/hash/MAC agreement and no pending prepare.
- The monotonic anchor is an in-memory test fake. This validates the supported host process-exclusion boundary, not TPM behavior, arbitrary direct SQLite writers, power-loss durability or physical hardware.
- PR #93 test HEAD `782b587b4e26898400b44473dd53b64423416066` passed Linux/Windows Node 22 and Node 26.13.1 CI run `43603350677`; the test passed in all four matrix jobs. Chromium visual regression run `43603350684` also passed on the same HEAD. These results validate the supported host process-exclusion boundary only.


## 2026-11-14 — DGM-MAT local-session clock validation

- Added bounded clock validation to `DgmMatLocalSessionProvider`: invalid/throwing/non-finite/negative-zero/out-of-Date-range values fail closed before bootstrap access, and the expiry timestamp is checked before the access token is cached.
- `getState()` now evaluates a validated clock even when no token exists, avoiding a short-circuit that could hide invalid clock state.
- Added regressions for invalid clocks before bootstrap and a clock that becomes invalid after the session response but before expiry is stored.
- The documentation-synchronized final PR #94 HEAD `9cea25e098bcd5c1467b05abc21c93921f23d1bc` passed CI run `43604372228` (run #604) on Linux/Windows with Node 22 and Node 26.13.1; both new tests passed in all four matrix jobs. Chromium visual run `43604372222` (run #524) passed on the same SHA.
- This remains unit-level clock validation, not live DGM-MAT or physical-PC evidence.


## 2026-11-15 — authenticated-only incident journal mode (PR #95 merged)

- PR #95 was squash-merged as `68be0150c8f5ecd5a59f28a99426110c0c9fed08` from final PR HEAD `514736e844a51da0d3b3e74f0485e6b535d14eb1`.
- CI run `43710997821` and Chromium visual run `43710997810` both completed successfully on that exact PR HEAD. CI covered Linux/Windows Node 22 and Node 26.13.1. Windows jobs also completed the existing native CNG, vault, identity and portable-bundle E2E steps.
- A fresh installation may use `authenticated_only` incident journaling only when the monotonic provider explicitly reports `unsupported`, no monotonic prepare is pending, the local monotonic generation is zero, and the SQLite SHA-256 + keystore-HMAC chain verifies.
- In this mode public incident append/update use the authenticated SQLite store directly. The host reports `rollbackProtection=unsupported` and `hardwareBacked=false`; it does not claim TPM or anti-rollback protection.
- The authenticated-only-specific host regression uses real temporary SQLite/WAL with a test fake secret vault and unsupported anchor. It verifies append/update, HMAC integrity, close/reopen persistence and rejection of a protected-to-unavailable downgrade. This test is not a native TPM test; the separate Windows CI CNG integration steps are distinct evidence.
- Once a protected installation is observed, a persistent enrollment marker is stored in the CNG vault. If the anchor later disappears, the host reports `recovery_required` and blocks writes. It must never downgrade.
- Unprovisioned, unavailable, mismatch, recovery-required, corrupt marker, pending-prepare and nonzero local-generation states remain write-blocked.
- HMAC protects against database-only modification while the original key is available. It does not detect restoration/truncation to an older internally valid SQLite backup. No production anti-rollback guarantee is claimed.

### Remaining production gates

1. Implement and physically validate a consented Windows TPM 2.0 provider with durable identity, clear/reprovision detection and atomic compare-and-advance.
2. Test prefix rollback, truncation, old backup restore, ambiguous TPM increment outcomes and physical power-loss/TPM-clear recovery.
3. Implement equivalent native providers for Linux, macOS and Android before enabling protected writes there.
4. Complete live read-only E2E and physical-PC lifecycle validation for DGM-MAT and VST.
5. Complete native desktop/mobile hosts, commercial installers, signing, licensing/activation, backup/restore and uninstall/update validation.


## 2026-11-16 — read-only Windows TPM metadata discovery

- The main branch resolves to commit `764b8328c42559677bb7b61ca1d4137ca586cc20`, whose tree contains the read-only `tpm-info` helper command and the native TBS integration test introduced by the changeset associated with PR #98.
- PR #98 head was `9589c813b44a6e2baf00b05a118aef262e66965e`. Office Kit CI run `43750126744` and Chromium visual run `43750126757` both completed successfully on that exact PR head.
- The CI matrix passed Linux and Windows on Node 22 and Node 26.13.1. The native test `native TBS TPM metadata probe never provisions an anchor or promotes journal protection` passed in both Windows jobs after the CNG helper was published. The earlier generic test invocation skips this helper-dependent test; the dedicated native integration step executes it.
- The implementation calls `Tbsi_GetDeviceInfo`, accepts only the documented current four-`UINT32` output layout and schema version 1, and distinguishes TPM 1.2, TPM 2.0, no compatible TPM, unsupported schema/version and API unavailability.
- This is metadata discovery only. It creates no TBS context, submits no TPM command, provisions no NV index, exposes no monotonic anchor, and cannot promote the journal to `protected`. A reported TPM 2.0 version does not prove physical TPM provenance, NV command permissions, a usable counter, atomic compare-and-advance, rollback resistance or successful hardware provisioning.
- Microsoft documents `Tbsi_GetDeviceInfo` as a version query with a buffer large enough for four 32-bit values and identifies `0x8028400F` as `TBS_E_TPM_NOT_FOUND`. The implementation ignores output fields on every non-success result. See the Microsoft API reference: https://learn.microsoft.com/en-us/windows/win32/api/tbs/nf-tbs-tbsi_getdeviceinfo and structure reference: https://learn.microsoft.com/en-us/windows/win32/api/tbs/ns-tbs-tpm_device_info.
- PR #98 lifecycle: closed without merge on 2026-11-16 after its changeset was found in `main` at `764b8328c42559677bb7b61ca1d4137ca586cc20` and the PR API reported `mergeable=false`. Its `merged_at` remains null. The code is present in `main`; do not describe PR #98 itself as merged.
- PR #99 documentation-only synchronization was squash-merged as `c98e03e315f6ed186fb69c610a81cbb1cf714876` from final HEAD `264b2892f3f6a9669be94baf388ab7c8da9f2460`; CI `43883635614` and visual `43883635450` passed on that same HEAD.
- The next security gate remains a separate, consented TPM 2.0 anchor provider with a documented command path, persistent NV identity, safe handling of clear/reprovision and ambiguous increment outcomes, and atomic compare-and-advance. Keep protected writes disabled until real hardware and physical-machine validation pass.


## 2026-11-16 — protected journal backup rollback and prefix truncation tests (PR #100)

- Added two Windows-host startup regressions: restoring a previously valid sequence-1 SQLite backup after the protected anchor advances to sequence 2 must fail with `monotonic_anchor_mismatch`; truncating a locally self-consistent event/MAC/snapshot prefix while leaving the protected checkpoint at sequence 2 must fail with `windows_host_incident_checkpoint_store_mismatch`.
- The SQLite database and WAL are real. The monotonic anchor and Windows host factories are test-only fakes. These tests exercise host recovery decisions; they do not prove TPM behavior, physical power-loss durability or hardware-backed rollback resistance.
 - Initial final-HEAD validation completed on `f5dd92a71a148b5cc10a0c296f52072c4e075c71`: CI run `43886278807` and Chromium visual regression run `43886278917` both passed on that exact SHA on 2026-11-16. The follow-up documentation-only commit must be revalidated independently; these earlier results are not treated as checks for a later SHA.
## 2026-11-17 — Windows TPM command capability discovery

- PR #102 was squash-merged as `5319c132386a6d619cafa13e0bf2669103623ce8`; final PR HEAD `707ad1c2f07347f3379df1293b9e82cc1b93642d`.
- CI run `44041193372` and Chromium visual run `44041192318` passed on the same PR HEAD.
- The native Windows helper now issues only `TPM2_GetCapability(TPM_CAP_COMMANDS)` after TPM 2.0 metadata detection. It reports firmware-advertised NV command codes but explicitly leaves TBS command permission, NV provisioning, monotonic anchor availability and protection promotion false.
- Windows Node 22/26 CI jobs built and exercised the helper. The test accepts `not_present` and `unavailable`; this does not prove a physical TPM responded. Linux jobs skip Windows-native steps.
- PR #103 was squash-merged as `51d5db49309e02f2e42594194ab778651e26d2ae` from final PR HEAD `dd6e74faf7d66b3f6459a397f3357b2bf759e5eb`; CI `44095809628` and visual `44095809554` passed on that same SHA. Its deterministic .NET harness validates no-session framing, exact lengths, response codes, `moreData`, bounded command counts, payload length and duplicate command rejection. The harness uses synthetic frames and is not physical TPM evidence.
- The actual TPM 2.0 provider, consented NV provisioning, atomic compare-and-advance, clear/reprovision handling and physical hardware validation remain unimplemented.

## 2026-11-17 — edition packaging gap

Issue [#104](https://github.com/AndreVazao/office-kit/issues/104) tracks delivery of isolated native hosts and production installers for all three editions. The current `build:all-editions` workflow builds separate source packages, but `tools/windows/build-host-bundle.ps1` is hard-coded to Universal and explicitly excludes DGM-MAT/VST adapters. DGM-MAT and VST still lack their own Windows desktop bundles/installers; Linux, macOS and Android native hosts/installers also remain pending. Do not describe source-package builds or the Universal portable bundle as commercial installers.

### Post-merge verification — 2026-11-17

Main merge commit `51d5db49309e02f2e42594194ab778651e26d2ae` passed CI `44096288229` and Chromium visual regression `44096287944` on the same SHA. Linux/Windows Node 22 and Node 26.13.1 passed; Windows native CNG, TPM parser protocol tests and portable bundle E2E passed. This validates the software and Windows CI environment, not a physical TPM or user-PC installation.


## 2026-11-17 — DGM-MAT/VST edition-specific Windows CLI entrypoints

A new implementation slice adds `packages/windows-host/src/edition-cli.mjs`, `dgmat-cli.mjs` and `vst-cli.mjs`. DGM-MAT and VST source packages expose only their own CLI subpath. Their persistent roots are separated under `%LOCALAPPDATA%\\OfficeKit\\DGM-MAT` and `%LOCALAPPDATA%\\OfficeKit\\VST`; the existing Universal root is unchanged.

The JSON-lines command loop starts disconnected and supports explicit `connect`/`disconnect`, read-only `snapshot`, `health`, non-secret `credential-status` and `shutdown`. Requests with any extra field are rejected, so credentials cannot be supplied through CLI arguments or control messages. The DGM-MAT host now reports only whether its bootstrap credential is configured, never the credential itself.

This is a source-package CLI increment. It is not an edition-specific portable bundle or installer. CI and visual regression on the final PR HEAD are required before integration; no live DGM-MAT/VST backend or physical-PC validation is claimed.


## 2026-11-17 — DGM-MAT/VST portable Windows bundle pipeline (validation pending)

PR #106 was squash-merged as `43f59f4f200041877c2cee6bbb7eb96096ce9fb8`. Its final PR HEAD `14c9e8d9e3863042fa1eba51db7133433df359ba` passed CI run [44102217430](https://github.com/AndreVazao/office-kit/actions/runs/44102217430) and visual run [44102217301](https://github.com/AndreVazao/office-kit/actions/runs/44102217301) on the same SHA. The merge commit passed push CI [44102956139](https://github.com/AndreVazao/office-kit/actions/runs/44102956139) and visual regression [44102956070](https://github.com/AndreVazao/office-kit/actions/runs/44102956070).

A follow-up branch, `feat/windows-edition-portable-bundles-2026-11-17`, adds a Windows portable bundle builder for DGM-MAT and VST. It obtains the exact source-file allowlist from `scripts/build-edition.mjs`, emits an edition-specific manifest and launcher, and rejects inclusion of the other adapter's source modules. Universal keeps its existing builder and data root.

The proposed Windows CI increment checks actual bundle contents against the source allowlist, signs the native CNG helper with a temporary CI-only code-signing certificate trusted only for the test, launches each shipped command file, and exercises the JSON-lines CLI in a clean temporary profile. The smoke tests require disconnected startup, no credential configured, explicit connect failure without an owner-provisioned credential, rejection of snapshots while disconnected, and an edition-scoped data directory. No backend is contacted because the temporary profiles contain no credentials.

This branch is not yet validated. Its CI must complete on the final branch/PR HEAD before integration. The resulting artifacts are portable runtime bundles, not MSI/MSIX installers or commercially signed releases. Live DGM-MAT/VST backend validation and physical-PC installation remain separate gates.


## 2026-11-21 — Current repository checkpoint after PR #107 and PR #111

- Main HEAD: `e4800a76747f84b35e0f14fa4babf071c2d30de2`.
- PR #107 delivered portable Windows bundles for Universal, DGM-MAT and VST. Final PR HEAD `75fd8d027d69d49fc11c0b20f7e1d58d5eece0e4`; squash merge `b27136a974d25bb1f3572a5bdb8700f359ac2627`. CI [44911614409](https://github.com/AndreVazao/office-kit/actions/runs/44911614409) passed Linux/Windows Node 22/26.13.1, including all three bundle E2E steps; visual regression [44911614342](https://github.com/AndreVazao/office-kit/actions/runs/44911614342) passed on the same PR HEAD.
- The bundle result is GitHub-hosted runner evidence only. It does not establish MSI/MSIX lifecycle, commercial signing/trust, live backend compatibility or physical-PC installation.
- Issue #110 remains open. PR #116 was squash-merged on 2026-11-22 as `540d7e3d4cec6ffe5df63587951c3c0b1d84a158` from final PR HEAD `dbb94763883c782e6f38040bf8e37ddfbd3a3a9f`; CI `45008801668` passed all Linux/Windows Node 22/26 jobs and visual regression `45008801688` passed on that exact PR HEAD. The production host no longer reads `OFFICE_KIT_CNG_SIGNER_THUMBPRINT`; without an authenticated publisher-policy provider it fails closed with `windows_host_publisher_policy_unavailable` before opening SQLite. This is a deliberate startup block, not a working production trust policy. Installer-authenticated SHA-256 SPKI pinning, exact signature-index/signer binding, explicit install/update and offline revocation policies, and native Windows positive/negative trust tests remain unimplemented.
- PR #111 added the third SQLite process-crash boundary and was squash-merged as `b8cff02dd9f74886df6c39895213cc03e31a4bbf` from final PR HEAD `362ac780cb7f9c31b7111ac6b7384a2179357abb`. CI [44912644014](https://github.com/AndreVazao/office-kit/actions/runs/44912644014) passed Linux/Windows Node 22/26.13.1; the new subtest was observed passing in all four job logs. Visual regression [44912644019](https://github.com/AndreVazao/office-kit/actions/runs/44912644019) passed on that exact PR HEAD.
- The new crash test uses real SQLite/WAL with `synchronous=FULL`, a real child process and an explicit test-only file-backed fake anchor. It verifies rollback of an interrupted finalization transaction and exactly-once recovery. It is not TPM, power-loss, hardware rollback-resistance or physical-PC evidence.
- Post-merge main CI [44913217716](https://github.com/AndreVazao/office-kit/actions/runs/44913217716) passed all four Linux/Windows Node 22/26.13.1 jobs; post-merge visual regression [44913217681](https://github.com/AndreVazao/office-kit/actions/runs/44913217681) passed on the merge commit.
- PR #108 remains a separate draft limited to `avatar-studio/`; it was not modified by this runtime pass.
- Open production gates remain: #110 Authenticode and publisher provisioning; #104 MSI/MSIX and native host lifecycle; #109 durable licensing/activation; #58 real TPM, power-loss and recovery validation; #57 live DGM-MAT session validation.


## 2026-11-21 — lifecycle store installation identity binding

PR #113 was squash-merged as `e4800a76747f84b35e0f14fa4babf071c2d30de2` from final PR HEAD `6c2295d569ed8b64170dcd3dcb641987b0399445`. On the exact PR HEAD, CI [44914347607](https://github.com/AndreVazao/office-kit/actions/runs/44914347607) passed Linux and Windows on Node 22 and Node 26.13.1; the two new partition-binding regressions were observed passing in all four job logs. Visual regression [44914336936](https://github.com/AndreVazao/office-kit/actions/runs/44914336936) passed on that same HEAD. Post-merge main CI [44914574477](https://github.com/AndreVazao/office-kit/actions/runs/44914574477) passed all four jobs and visual regression [44914574487](https://github.com/AndreVazao/office-kit/actions/runs/44914574487) passed on the merge commit.

The store now rejects a record whose `installationId` differs from its SQLite partition on both save and load. This prevents a mismatched persisted JSON record from making the lifecycle controller pass another installation ID to the injected driver. The new store regression uses a real `node:sqlite` connection with an in-memory test database. The separate host-composition test persists through the host's real SQLite file across close/reopen, but its OS/package driver remains injected/fake. This is a partition-consistency fix, not authenticated-record tamper protection, an MSI/MSIX installer, a native Windows service driver or physical-PC validation.


## Licensing — same-host multi-process seat enforcement (2026-11-21)

- PR #115 adds a real `node:sqlite`/WAL test with two independent Node.js child processes activating the same one-seat entitlement concurrently.
- The test holds a real `BEGIN IMMEDIATE` reservation until both processes reach the registry transaction boundary, then verifies one activation success, one `installation_limit_reached` rejection, and exactly one active installation after database reopen.
- Exact tested HEAD: `0b4bbcf12716ef856f1c66e89ebdd9a07de5f590`; CI [44916584036](https://github.com/AndreVazao/office-kit/actions/runs/44916584036) passed Linux/Windows Node 22 and 26.13.1; visual [44916584062](https://github.com/AndreVazao/office-kit/actions/runs/44916584062) passed on the same SHA.
- The verifier is test-only and deterministic. The result proves same-host local-database serialization, not signed-license production trust, cross-PC/offline seat enforcement, power-loss durability, or physical-host installation.
- Still pending: native host activation composition, production issuer key management/rotation, durable platform identity, activation UX, backup/restore and security review.


## 2026-11-23 — VST authentication boundary and Windows CNG nullability

- PR #132 is integrated as `2dcfcb6d892ebdcf454855d736a3dc086df31869` from final PR HEAD `793c11fbd5ad8cf7992aff855ae40b62ab20a869`. CI [45207975655](https://github.com/AndreVazao/office-kit/actions/runs/45207975655) and visual regression [45207975761](https://github.com/AndreVazao/office-kit/actions/runs/45207975761) passed on the same PR HEAD. The VST adapter now classifies `/health` as public, sends no `X-Token` to it, and isolates public probe failures from private session rejection. Private observer/cockpit routes remain authenticated. Issue #129 is closed.
- PR #133 is integrated as `d97522e5f3797ee232e5fde74185805eb5a13aea` from final PR HEAD `33a749b3542d5c28d96adb3fadba09b3b6480a9b`. CI [45211264089](https://github.com/AndreVazao/office-kit/actions/runs/45211264089) and visual regression [45211264197](https://github.com/AndreVazao/office-kit/actions/runs/45211264197) passed on the same PR HEAD. The CNG helper now checks `AlgorithmGroup` for null before comparing with RSA; the four CS8602 warnings are absent from both Windows build logs. Focused tests reject null and non-RSA groups and accept RSA. Issue #130 is closed.
- Windows CI also completed the native CNG protocol and persistence tests plus Universal, DGM-MAT and VST portable bundle smoke tests on both Node 22 and Node 26.13.1.
- These are GitHub-hosted runner results. They do not prove physical-PC installation, production Authenticode trust, MSI/MSIX lifecycle, live VST/DGM-MAT connectivity or TPM-backed anti-rollback.
- Next security priority remains issue #110: authenticated installer-provisioned publisher policy, SHA-256 SPKI identity, exact signature/signer binding, separate install/update and offline-startup revocation policy, and native Windows positive/negative trust tests. Production Windows startup remains fail-closed until that policy exists.


## 2026-11-24 — WinTrust validation and newly identified production blockers

- Repository audit: main is at `027851c04ff1b23d239b90a06bfc4ef84aecf425`; PR #139 is the only active runtime implementation PR and remains Draft. PR #108 remains a separate Avatar Studio Draft limited to `avatar-studio/`.
- PR #139 exact audited HEAD before this documentation refresh: `bb457884444d14eae7e8d51cd162338c84291c56`. CI run [45403375515](https://github.com/AndreVazao/office-kit/actions/runs/45403375515) passed all four Linux/Windows Node 22/26.13.1 jobs; visual regression [45403375437](https://github.com/AndreVazao/office-kit/actions/runs/45403375437) passed on that same SHA. Both Windows jobs executed CNG publisher-policy bootstrap, native WinTrust primary-signature/revocation integration, CNG persistence/isolation, VST/DGM-MAT vault/session tests and all three portable bundle E2E steps. The documentation refresh creates a new PR head and requires fresh CI/visual validation; these earlier results do not authorize that later head.
- Native WinTrust evidence is bounded: the integration uses the Microsoft-signed Node runtime fixture, verifies online and cache-only revocation, then rejects a tampered copy. It does not yet cover the complete expired/revoked/untrusted/unknown-revocation/multiple-signature/policy-ACL matrix, commercial publisher trust, installer invocation or physical-PC acceptance.
- Issue [#140](https://github.com/AndreVazao/office-kit/issues/140) remains open. The current absolute-path resolver still derives the Windows root from inherited `SystemRoot`/`WINDIR`; a forged but internally consistent local root is not independently authenticated. Decoy executable tests and a trusted installer/launcher OS-root boundary remain required.
- Issue [#141](https://github.com/AndreVazao/office-kit/issues/141) remains open. The signed publisher-policy envelope is stored under the per-user data root, whose ACL permits the current user to replace it. Signature validity does not prevent replay of an older authentic envelope. A protected monotonic high-water mark outside the user-writable profile, atomic/crash-recoverable update and restore/replay tests are required.
- Issue [#110](https://github.com/AndreVazao/office-kit/issues/110) remains the parent release gate; #104 must provision the policy through a signed installer/update flow before ordinary Windows startup can be enabled.
- No merge, production readiness claim, backend credential access, trust-store mutation or external infrastructure change was performed. Windows host startup remains fail-closed until the installer and policy freshness/trust boundaries are complete.


## 2026-11-25 — current validation and production boundaries

## 2026-11-25 — installer trust-root evaluation and repository evidence

Repository audit at 2026-11-25 13:22 UTC:
- Main HEAD: `027851c04ff1b23d239b90a06bfc4ef84aecf425` (PR #138 removal of an unreviewed WinTrust test).
- PR #139 remains open, Draft and mergeable at `13b190de4c4a0e18cb1ba33c9ad2d8e9344629fb`. CI [45405580412](https://github.com/AndreVazao/office-kit/actions/runs/45405580412) passed all four Ubuntu/Windows Node 22/26.13.1 jobs; visual regression [45405580584](https://github.com/AndreVazao/office-kit/actions/runs/45405580584) passed on the same exact HEAD.
- PR #108 remains a separate Avatar Studio Draft at `0bae4e7b7095863efe04d5b76f480cdcf69603d2`. CI [45564991138](https://github.com/AndreVazao/office-kit/actions/runs/45564991138) passed all four Linux/Windows Node 22/26.13.1 jobs and visual regression [45564991305](https://github.com/AndreVazao/office-kit/actions/runs/45564991305) passed on that exact HEAD. Its changed files are confined to `avatar-studio/`; its real-browser acceptance harness and external GLB validation remain outstanding.
- Repository listing returned 94 branches, two open PRs and nine open issues. No direct main commit or merge was made in this checkpoint.

### Windows installer trust-root decision remains open

Issue [#104](https://github.com/AndreVazao/office-kit/issues/104) now records the package-format evaluation. The current portable `.cmd` launcher starts Node before verifying it, and the .NET CNG helper is a child process, not a trusted parent. Neither can be treated as the trust root for the executable that starts it. The builder's environment-based Node/helper discovery is a build/test mechanism, not a production installation boundary.

Microsoft's current packaging constraints were checked:
- MSIX requires a signed package and a trusted publisher chain for deployment. MSIX does not support Windows drivers or per-user Windows services; it supports session-0 per-machine services under LocalSystem, LocalService or NetworkService. See [MSIX signing](https://learn.microsoft.com/windows/msix/package/signing-package-overview) and [desktop app preparation/limitations](https://learn.microsoft.com/windows/msix/desktop/desktop-to-uwp-prepare).
- A fully verified MSI installation requires a signed package, internal cabinets or signed external cabinets with correctly authored `MsiDigitalSignature`/`MsiDigitalCertificate` tables, and custom actions stored within the package or installed with it. The external-cabinet tables are not blanket verification of arbitrary files copied by an external script. See [fully verified signed installation](https://learn.microsoft.com/en-us/windows/win32/msi/authoring-a-fully-verified-signed-installation) and [external cabinet signature scope](https://learn.microsoft.com/en-us/windows/win32/msi/digital-signatures-and-external-cabinet-files).

No format is selected. A prototype must prove package trust and publisher identity on supported Windows versions, map the required per-user/per-machine host lifecycle, and test install/upgrade/rollback/repair/uninstall separately for Universal, DGM-MAT and VST. Do not promote a CMD/PowerShell wrapper to a bootstrapper or call an unsigned helper to establish its own trust.

### Remaining security boundaries

- Issue [#140](https://github.com/AndreVazao/office-kit/issues/140): absolute System32 paths still derive from inherited `SystemRoot`/`WINDIR`. The current portable launcher is not a trusted parent; a native OS-root API inside the child helper cannot retroactively authenticate that helper's launch. Keep the issue open until a package/launcher trust root and constrained authenticated handoff exist, followed by adversarial decoy-executable tests.
- Issue [#141](https://github.com/AndreVazao/office-kit/issues/141): the signed policy's version is not compared with a protected high-water mark. The default monotonic anchor provider is explicitly unsupported; the current TPM query is read-only capability discovery and does not provision/read/write an NV counter. Do not substitute user-writable SQLite or call the CNG Software KSP key TPM-backed. Keep the host fail-closed until an independently protected, crash-recoverable anchor and replay/restore tests exist.
- Issue #110 remains the parent Authenticode production gate. Issue #104 owns the signed installer/update transaction and atomic CNG key/policy provisioning.

The green PR #139 workflows prove the current implementation slice on its exact GitHub-hosted CI SHA only. They do not prove a signed commercial installer, physical-PC installation, a trusted OS-root handoff, TPM anti-rollback or production publisher trust.

PR #139's four Linux/Windows Node 22/26.13.1 CI jobs and its browser visual regression both passed on the exact HEAD `13b190de4c4a0e18cb1ba33c9ad2d8e9344629fb`. This is repository-runner evidence. The PR remains Draft because the installer trust root, authenticated System32 handoff, publisher-policy anti-replay anchor, complete certificate/revocation matrix and physical-PC lifecycle validation are not complete.

The active runtime security implementation remains confined to PR #139. PR #108 is an independent Avatar Studio Draft and is not part of the Windows host/runtime work. The Universal edition remains backend-neutral; DGM-MAT and VST adapters and session providers stay edition-specific.


## 2026-11-25 — exact-head evidence update

Main HEAD `027851c04ff1b23d239b90a06bfc4ef84aecf425` has passing push CI [45221372710](https://github.com/AndreVazao/office-kit/actions/runs/45221372710) and visual regression [45221372578](https://github.com/AndreVazao/office-kit/actions/runs/45221372578). PR #139 HEAD `c64e45522b71cc5cc6bbcaa3d8dc4e270afa7899` passed four Linux/Windows Node 22/26.13.1 jobs in CI [45624054630](https://github.com/AndreVazao/office-kit/actions/runs/45624054630) and visual regression [45624032952](https://github.com/AndreVazao/office-kit/actions/runs/45624032952) on the same SHA. A subsequent documentation-only commit changes the PR head and requires its own checks.

PR #108 HEAD `0bae4e7b7095863efe04d5b76f480cdcf69603d2` passed its four-job CI [45564991138](https://github.com/AndreVazao/office-kit/actions/runs/45564991138) and visual regression [45564991305](https://github.com/AndreVazao/office-kit/actions/runs/45564991305). It remains Draft, 24 commits behind main, and its browser/GLB acceptance is incomplete.


## 2026-11-27 — unsigned MSIX structural prototype and CI correction

PR #139 added an isolated MSIX packaging experiment under tools/windows/msix-prototype/. On the code checkpoint 2ead8f6a544303e5525bacbe37db5c4a23c38bf5, CI [#46008048821](https://github.com/AndreVazao/office-kit/actions/runs/46008048821) passed all four Ubuntu/Windows Node 22/26.13.1 jobs and visual regression [#46008048810](https://github.com/AndreVazao/office-kit/actions/runs/46008048810) passed on the same SHA. Both Windows jobs built the .NET probe, ran the forged-SystemRoot/WINDIR check, built and unpacked the unsigned MSIX, inspected the manifest/block map/executable, and completed the existing CNG/WinTrust and three portable edition bundle tests.

The MSIX output is deliberately unsigned and uses a development-only publisher. The bootstrapper executable is still a diagnostic probe: it reports GetSystemDirectoryW and package identity, then exits. It does not launch Node, authenticate a parent/child handoff, install/activate the package, demonstrate runtime PICE tamper blocking, or implement upgrade/rollback/repair/uninstall. Issues #104, #110, #140 and #141 remain open. No installer or production readiness is claimed.

The preceding exact head 868769e291613ac12c02c724779943ae11c946e8 had a real test failure: windows-service-inspection.test.mjs still expected 60 seconds to be rejected after the implementation raised its maximum to 90 seconds to accommodate the 60-second CIM operation timeout plus process overhead. The test was corrected on 2ead8f6 to reject values below 250 ms and above 90 seconds, and to accept/assert the 90-second upper boundary. No failing test was skipped or suppressed.

The MSIX prototype build is being hardened to refuse filesystem roots, the repository root, output paths containing the repository, reparse-point output directories and non-empty output directories. It no longer recursively deletes a caller-supplied output path. New Windows CI tests verify that a sentinel file in a non-empty output directory remains unchanged. This additional guard is awaiting validation on the next exact PR head.

### 2026-11-28 — signed MSIX installation and Shell activation experiment

- [x] Extend the probe to query GetCurrentPackageFullName and GetCurrentPackageFamilyName and write a package-scoped LocalState marker when activated with package identity.
- [x] Add an ephemeral-certificate Windows integration test: sign the experimental MSIX, import its public certificate into the disposable runner's Local Machine Trusted People store, install with Add-AppxPackage, activate through Windows Shell AppsFolder, verify package identity and GetSystemDirectoryW output, inspect the installed PICE declaration, uninstall and remove the temporary certificate.
- [x] Code checkpoint dc8c202e89db51be93fe51b319bcd60c6d92bbc8: CI run [46150519236](https://github.com/AndreVazao/office-kit/actions/runs/46150519236) passed all four Ubuntu/Windows Node 22/26.13.1 jobs; the install/activation step passed on both Windows jobs. Visual regression [46150519209](https://github.com/AndreVazao/office-kit/actions/runs/46150519209) passed on the same SHA.
- [ ] Validate runtime PICE tamper blocking; a manifest declaration and successful installation are not that test.
- [ ] Replace the diagnostic probe with a production launcher only after signed publisher trust, CNG policy provisioning, SystemRoot authority handoff and authenticated child/IPC boundaries are implemented.
- [ ] Validate upgrade, rollback, repair, retained-data policy, complete uninstall and physical Windows acceptance.
- [ ] Keep the self-signed certificate strictly test-only; no production publisher identity or secret is stored in the repository.

The later README correction and canonical documentation commits are not covered by the dc8c202 checks. Require fresh CI and visual regression on the resulting exact PR HEAD. The experiment remains a hosted-runner integration test, not physical-PC acceptance or a production installer.


## Exact-head evidence refresh — 2026-11-29

Code/test evidence checkpoint (before this documentation-only refresh): `99535de77c77356bcb1b92c54bc90ea2b67b079a`. The six documentation updates below are later commits and require fresh exact-head CI and visual validation.

- Office Kit CI [#46156068893](https://github.com/AndreVazao/office-kit/actions/runs/46156068893): all four Ubuntu/Windows Node 22/26.13.1 matrix jobs passed. Both Windows jobs passed the MSIX output-directory safety checks, unsigned package build/unpack, ephemeral-certificate package signing/install/Shell activation, installed PICE process-trust-label inspection, write-handle denial check, native WinTrust/CNG tests and the Universal/DGM-MAT/VST portable bundle E2E tests.
- Visual regression [#46156068879](https://github.com/AndreVazao/office-kit/actions/runs/46156068879): passed on the same exact HEAD.
- The installed-package test reports `processTrustLabelAceVerified=true` and `packageExecutableWriteAccessDenied=true`. It deliberately reports `runtimeTamperBlockingVerified=false`: no offline/privileged package modification or Windows repair/remediation was simulated.
- The MSIX entry point remains a diagnostic probe. It does not launch Node, authenticate a host process, or establish parent/child IPC. The production SystemRoot resolver still consumes inherited SystemRoot/WINDIR; a matching forged pair can still select a decoy root. Issue #140 remains open.
- No protected monotonic publisher-policy high-water mark exists; the default anchor remains unsupported/fail-closed. Issue #141 remains open.

These checks apply only to this exact GitHub-hosted CI HEAD. They do not establish commercial publisher trust, physical-PC acceptance, production installer/update/repair/uninstall, runtime PICE tamper remediation, authenticated host handoff, or anti-replay. Keep PR #139 Draft and do not merge on this evidence alone.

## 2026-11-29 — exact current Windows/MSIX evidence


## Exact-head evidence refresh — 2026-11-29 13:45 UTC

- Main remains `027851c04ff1b23d239b90a06bfc4ef84aecf425`. The current PR #139 head is `f4714d1be24a2bf133f8c798cf9c61e3d07143ea`, 121 commits ahead and zero behind main; it remains open, mergeable and Draft.
- Office Kit CI [#46257920993](https://github.com/AndreVazao/office-kit/actions/runs/46257920993) completed successfully on this exact HEAD in all four matrix jobs (Ubuntu/Windows, Node 22/26.13.1). The two Windows jobs executed the native WinTrust/CNG tests, MSIX output-directory safety checks, package build, ephemeral-certificate signing/install/Shell activation test, PICE process-trust-label inspection, write-handle denial, and Universal/DGM-MAT/VST portable bundle E2E checks. Linux jobs ran the core tests and source-package builds; Windows-only steps were skipped on Linux as intended.
- Visual regression [#46257920981](https://github.com/AndreVazao/office-kit/actions/runs/46257920981) passed on the same exact HEAD; its Chromium responsive viewport render/check and screenshot upload steps completed successfully.
- The latest commit on this HEAD is `f4714d1be24a2bf133f8c798cf9c61e3d07143ea` (`fix(msix): pass explicit separator array to path normalization`), correcting the PowerShell/.NET `TrimEnd` overload used by the package-path assertion.
- The activation test uses a per-run self-signed development certificate and a disposable GitHub-hosted Windows runner. It verifies installed package identity, the PICE manifest declaration, presence of the Process Trust Label ACE and denial of a write handle from the ordinary CI process; it also checks package uninstall and temporary certificate cleanup. It explicitly does **not** claim runtime/privileged tamper blocking or production publisher trust.
- The packaged .NET executable remains a diagnostic probe: it does not launch Node, authenticate a parent/child handoff, or establish IPC. The production resolver still has the inherited SystemRoot/WINDIR trust-root gap (#140); publisher-policy anti-replay remains unimplemented (#141). Installer/update/rollback/repair/uninstall and physical-PC acceptance remain open (#104/#110).
- PR #108 remains isolated to `avatar-studio/`, exact HEAD `333be38ec587eff615ec0eb46faab0997c151052`, 235 commits ahead and 24 behind main. CI [#46156429646](https://github.com/AndreVazao/office-kit/actions/runs/46156429646) and visual regression [#46156429634](https://github.com/AndreVazao/office-kit/actions/runs/46156429634) passed on that exact SHA. Browser/GLB acceptance remains separate and pending.
- Repository inventory at this checkpoint: 94 branch refs, two open PRs (#139 and #108), and ten open issues (#57, #58, #104, #109, #110, #121, #124, #140, #141, #142). Issues #104, #109, #110, #121, #124, #140, #141 and #142 remain production gates; #57 and #58 retain DGM-MAT/SQLite lifecycle work.
- These results are GitHub-hosted CI evidence, not physical-PC acceptance, commercial publisher validation, live DGM-MAT/VST connectivity, or production readiness for any edition. Keep PR #139 Draft; do not merge on this evidence alone.


### Evidence classification

- **Native Windows integration on hosted runners:** signed package deployment, Shell activation, package identity, CNG/WinTrust, and the installed package ACL checks.
- **Unit/source/package checks:** cross-platform core tests, source-package build/closure and portable edition bundle tests.
- **Visual integration:** Playwright Chromium responsive rendering on the visual workflow.
- **Not performed:** physical PC install/update/repair/uninstall, commercial CA chain, privileged/offline package tampering, runtime PICE remediation, TPM NV anti-replay, authenticated Node handoff, or live backend E2E.

## 2026-11-29 — real MSIX activation test failure and correction

The documentation-updated checkpoint `15a6864f241140f5e0fbde6e73438b6af30ddc79` exposed a real Windows Node 26.13.1 failure in the signed MSIX activation integration step. CI [#46269700260](https://github.com/AndreVazao/office-kit/actions/runs/46269700260) failed only in the Windows Node 26.13.1 job; Ubuntu Node 22/26 and Windows Node 22 passed. Visual regression [#46269700240](https://github.com/AndreVazao/office-kit/actions/runs/46269700240) passed on the same failing code/documentation HEAD.

The failing PowerShell assertion reported that the activation marker object had no `ok` property. The test did not treat the marker as valid and the workflow remained red. The correction on code checkpoint `5acd9586d0329d030edf5c100f7d0795f1f5ef39` serializes the diagnostic result once while its compile-time anonymous type is available, writes that exact UTF-8 JSON string to both stdout and the package LocalState marker, and validates that the marker is a non-empty JSON object with the required `ok` and `probeOnly` fields before reading it. This preserves the integration assertion; it does not skip, fake or weaken it.

Fresh CI and visual regression are required on the documentation-updated head created after this correction. The runs associated with `5acd958` are separate from the earlier failed run and must not be conflated. The MSIX experiment remains test-only: ephemeral self-signed publisher, hosted Windows runners, no Node launch, no authenticated IPC, no commercial trust, no privileged/runtime tamper-remediation proof and no physical-PC acceptance. Issues #104, #110, #140 and #141 remain open. PR #139 stays Draft.


## 2026-11-29 — authenticated host handoff design checkpoint

Added `native/windows/OfficeKit.Bootstrapper/HANDOFF_PROTOCOL.md` and linked it from the isolated bootstrapper README. This defines the next security boundary before implementation: the receiver must independently prove the actual creating process and its package identity; a named-pipe name, PID, command line, environment value, same-user ACL or self-reported JSON field is insufficient. A private inherited anonymous pipe remains only a transport candidate and must be paired with explicit handle inheritance plus independently verified parent/child identity.

The frame contract is one-shot, versioned, bounded to 16 KiB, bound to installation ID and exactly one edition, and carries no arbitrary arguments or environment overrides. Rejected handoffs must fail before SQLite, CNG policy, credentials or backend adapters open. The document includes adversarial tests for direct launch, same-user substitution, PID reuse, handle substitution, malformed/replayed frames and decoy executables.

No launcher, IPC transport or production resolver was changed. The MSIX executable remains a diagnostic probe. Issue #140 remains open; #104, #110 and #141 remain independent production gates. This design-only documentation update requires fresh CI and visual validation on its final exact HEAD.


## 2026-11-29 — process identity API research

Added `native/windows/OfficeKit.Bootstrapper/PROCESS_IDENTITY_API_RESEARCH.md`. It maps documented Windows APIs for querying process image, package family/full name, process ID and creation time through a process handle, and for restricting inherited handles with STARTUPINFOEX/HANDLE_LIST. The note explicitly separates these primitives from creator authentication: a process handle binds queries to one process object, but does not by itself prove who created the child; a parent-process attribute, PID, private inherited pipe, nonce or same-user ACL is not sufficient authentication.

No launcher, IPC transport, production resolver or Node startup path changed. The native diagnostic probe remains probe-only. Issue #140 stays open until a native adversarial harness proves the complete peer relationship or the design is rejected and replaced.


## Global audit checkpoint — 2026-12-07 13:26 UTC

- **Main:** `027851c04ff1b23d239b90a06bfc4ef84aecf425`; latest repository push remains 2026-12-02 and no new main commit was observed. The repository API reports 12 open items (10 issues and two PRs); the first branches page returns 100 entries, so this is not a complete branch count.
- **PR #139 current HEAD:** `3e3f4f196c70f0a18df6ee0e7a8fb3a44f8f06db`, open, Draft, mergeable, 158 commits, 41 files. Exact-SHA workflow lookup returns CI #46892101365 and visual #46892101377, both completed successfully. These checks predate this documentation-only checkpoint commit and must be rerun on any resulting HEAD.
- **PR #108 current HEAD:** `37ec1fba32b6be879b448c9c511591947339549c`, open, Draft, mergeable, 244 commits, 10 files. Exact-SHA workflow lookup returns CI #46815237512 and visual #46815237554, both successful. Its recorded base SHA is `43f59f4f200041877c2cee6bbb7eb96096ce9fb8`, which differs from current main; reconcile before merge. Browser and external GLB acceptance remain separate from CI.
- **Windows trust boundary:** `windows-system-executable.mjs` still derives SystemRoot from inherited SystemRoot/WINDIR and checks consistency, absolute drive path and UNC rejection. The native bootstrapper uses GetSystemDirectoryW but explicitly reports `probeOnly=true`; it does not yet launch the host or establish authenticated IPC. The handoff parser validates framing and fields but has no durable replay state or authenticated transport. Issues #140 and #141 remain open.
- **Repository governance:** rulesets API returned an empty list. No administrative settings were changed. Issue #142 remains open.
- **Product boundary:** Universal remains backend-neutral; DGM-MAT and VST adapter/session and credential boundaries remain separate. No private backend, account, credential or external infrastructure was accessed.
- **Evidence boundary:** CI success is not physical-PC installation acceptance, commercial Authenticode validation, TPM monotonic protection, authenticated IPC, or production certification. No merge or production-readiness claim is made.


## Global audit checkpoint — 2026-12-08 13:13 UTC

- **Main:** `027851c04ff1b23d239b90a06bfc4ef84aecf425`; latest integrated commit remains the 2026-11-23 WinTrust test-removal commit. No new main commit was found.
- **Open work:** two open Draft PRs and ten open issues. Branch search returned 94 entries on its first page; the continuation returned no additional entries.
- **PR #139:** current HEAD `1cbea659643f27ba4c1c721c95b9c30f972a5290`, base `027851c04ff1b23d239b90a06bfc4ef84aecf425`, open, Draft, mergeable, 159 commits and 41 changed files. Exact-HEAD CI run [47830947170](https://github.com/AndreVazao/office-kit/actions/runs/47830947170) and visual run [47830947213](https://github.com/AndreVazao/office-kit/actions/runs/47830947213) both completed successfully on this SHA. Windows Node 22/26 jobs exercised native CNG, WinTrust, bootstrap probe, handoff-frame parser, process-identity lab, MSIX prototype and isolated Universal/DGM-MAT/VST bundles. Linux jobs ran cross-platform core validation; Windows-only steps were skipped there by design.
- **PR #108:** HEAD `37ec1fba32b6be879b448c9c511591947339549c`, base SHA `43f59f4f200041877c2cee6bbb7eb96096ce9fb8`, 244 commits ahead and 24 behind current main. CI [46815237512](https://github.com/AndreVazao/office-kit/actions/runs/46815237512) and visual [46815237554](https://github.com/AndreVazao/office-kit/actions/runs/46815237554) passed on that exact PR SHA on 2026-12-02. Reconcile the base divergence and complete manual browser/GLB acceptance before integration.
- **Security boundary:** `windows-system-executable.mjs` still derives System32 from inherited `SystemRoot`/`WINDIR`; the native bootstrapper uses `GetSystemDirectoryW` but remains probe-only and does not launch Node. `HandoffFrameProtocol.cs` validates a bounded frame and nonce format, but its own test output explicitly states that nonce is not generated/authenticated, the parser is stateless, and replay protection, sender authentication and IPC transport are not implemented. Issues #104, #110, #140 and #141 remain production gates.
- **Evidence boundary:** successful CI includes native Windows API/CNG tests on GitHub-hosted runners and portable bundle E2E; it does not establish commercial publisher trust, protected TPM anti-rollback, a trusted production launcher, physical-PC installation/upgrade/recovery/uninstall, or live backend acceptance.
- **Product boundary:** Universal remains backend-neutral; DGM-MAT and VST adapters/session credentials remain edition-specific. No backend, private credential, account or external infrastructure was accessed. No merge or production-readiness claim is made.

## Exact-head checkpoint — 2026-12-12

- **PR #139:** open, Draft and mergeable at `0d2240391836193bc90467e6deccdc6b900d0c4e`; 165 commits ahead of main and zero behind at this audit.
- **Exact-head CI:** run [48840649162](https://github.com/AndreVazao/office-kit/actions/runs/48840649162) passed all four Ubuntu/Windows × Node 22/26.13.1 jobs.
- **Exact-head visual regression:** run [48840649067](https://github.com/AndreVazao/office-kit/actions/runs/48840649067) passed.
- Windows jobs executed the System32 API probe under normal and forged matching `SystemRoot`/`WINDIR`, handoff-frame protocol checks and the process-identity adversarial lab. These remain isolated experiments: the native bootstrapper is not the production package entry point, does not launch Node and does not establish an authenticated production IPC channel.
- Production resolver still derives System32 from inherited environment variables. Policy anti-replay still lacks a protected monotonic high-water mark. Installer provisioning, complete native certificate/revocation matrix and physical-PC acceptance remain open under #104, #110, #140 and #141.
- Repository governance issue #142 remains open; no branch protection or ruleset settings were changed.
- **Scope:** this checkpoint records PR #139 only. No Avatar Studio/#108, VST backend, DGM-MAT backend, main branch or external infrastructure was modified.
- CI success is not commercial publisher trust, TPM rollback protection, production installer acceptance or physical-device certification. Keep PR #139 Draft and fail-closed.


## 2026-12-14 — Windows packaged Node child identity probe

PR #139 branch `feat/authenticode-wintrust-primary-mainline-2026-11-23` gained an isolated MSIX activation experiment. After Windows Shell activates the package bootstrapper, the native probe starts only the package-local `node.exe` with `CreateProcessW`. It retains the returned process handle and queries the child image path (`QueryFullProcessImageNameW`) and package full name (`GetPackageFullName`) through that handle. The test requires the child image to be the exact package-local Node runtime, the package full name to match the activated bootstrapper, and the fixed inert timer process to exit successfully. It does not trust or reopen a PID supplied by the child. The probe does not start the Office Kit host or any backend.

This is a narrow package-identity inheritance experiment, not creator authentication or authenticated IPC. It does not close #140, establish PICE runtime tamper blocking, commercial publisher trust, anti-replay, installer lifecycle or physical-PC acceptance. Code/test HEAD `279e25ffd491b149290caea2c642148b3b89db8b` passed CI [#49288921905](https://github.com/AndreVazao/office-kit/actions/runs/49288921905) in all four Ubuntu/Windows Node 22/26.13.1 jobs and visual regression [#49288922001](https://github.com/AndreVazao/office-kit/actions/runs/49288922001). Both Windows jobs passed the MSIX activation and packaged Node child identity assertions. A later documentation-only commit requires exact-head workflows of its own. Keep PR #139 Draft and unmerged. Do not modify Avatar Studio/PR #108, VST/DGM-MAT backends, `main`, or repository administration from this workstream.


## 2026-12-14 — Avatar Studio merged; project persistence acceptance now automated

- Main is `691c0c6fc67cbf9b2e4b02572a5b21af9bd99841`. Avatar Studio PR #108 was squash-merged on 2026-12-13. The merged module remains isolated under `avatar-studio/`; it does not become an Office Kit runtime authority or backend.
- The merged Studio acceptance evidence is Chromium browser run [#49117731314](https://github.com/AndreVazao/office-kit/actions/runs/49117731314) and independent external GLB playback [#49151956142](https://github.com/AndreVazao/office-kit/actions/runs/49151956142). The André High GLB was reimported with 189 SkinnedMesh objects and five clips (Idle, Walk, Sit, Talk, Work); the external player's timeline advanced for each clip. Post-merge main CI [#49153231542](https://github.com/AndreVazao/office-kit/actions/runs/49153231542) and visual regression [#49153231563](https://github.com/AndreVazao/office-kit/actions/runs/49153231563) passed.
- PR #143 adds versioned local `.avatar.json` save/open, strict schema/range validation, a 256 KB import cap, privacy-safe configuration serialization and rejected-import non-mutation checks. Its browser acceptance harness is now explicitly executed by a dedicated Ubuntu/Node 26.13.1 CI job; the responsive visual workflow remains separate.
- Exact PR #143 HEAD `9b27a83b28f36c86ebe6467064dd8bf7e75bc937`: CI [#49300264332](https://github.com/AndreVazao/office-kit/actions/runs/49300264332) passed all five jobs (the new browser acceptance job plus the four existing Linux/Windows Node 22/26.13.1 jobs); visual regression [#49300264065](https://github.com/AndreVazao/office-kit/actions/runs/49300264065) passed on the same SHA. The browser job executed the actual save/download, reopen/restore, privacy-safe schema, invalid-import rejection without live-state mutation, quality harness, GLB export/reimport and external playback checks. The generated GLB was 4,856,928 bytes, with 189 skinned meshes and five clips with 86 tracks each; browser errors/dialogs were zero. Artifact [16759011378](https://github.com/AndreVazao/office-kit/actions/runs/49300264332/artifacts/16759011378) retains nine acceptance files for 14 days.
- PR #143 remains open and Draft; no merge was performed. These CI/browser results do not replace physical-device, cross-browser, accessibility, or commercial production acceptance.
- PR #139 remains open and Draft at its previously validated HEAD `a9c601e4fb509f973a9ff4d212bdb59df0da9d7b`; comparison with current main `691c0c6fc67cbf9b2e4b02572a5b21af9bd99841` is 172 ahead and 1 behind. Its exact-head CI [#49289600548](https://github.com/AndreVazao/office-kit/actions/runs/49289600548) and visual regression [#49289600533](https://github.com/AndreVazao/office-kit/actions/runs/49289600533) passed before any subsequent documentation changes. The branch has not yet been reconciled with the new main commit; do not carry those results forward to a later HEAD.
- Issues #104, #110, #140 and #141 remain production/security gates. The package-child experiment is not authenticated IPC or a production host launch; inherited SystemRoot/WINDIR provenance, protected anti-replay, installer provisioning, commercial publisher trust and physical-PC acceptance remain unresolved.
- This checkpoint is being added to the existing PR #139 documentation branch, not directly to main. Main's canonical documentation remains unchanged until a reviewed documentation-bearing PR is integrated. Universal remains backend-neutral; DGM-MAT and VST remain isolated editions and their backend repositories are not modified here.


## 2026-12-15 — PR #143 integrated; PR #139 reconciled and exact-head validated

- Main HEAD is `eb8e091b99480cf223824f4e0e14e2a089223e9a`. PR #143 was squash-merged on 2026-12-15. It adds local versioned `.avatar.json` save/open, schema validation, 256 KB import cap, privacy-safe serialization and invalid-import non-mutation checks. Avatar Studio remains a self-contained module and does not connect to VST/DGM-MAT backends.
- Main post-merge visual regression [#49552833205](https://github.com/AndreVazao/office-kit/actions/runs/49552833205) passed. Main CI [#49552833200](https://github.com/AndreVazao/office-kit/actions/runs/49552833200) had an initial browser acceptance failure at the external GLB player's fixed 650 ms timeline assertion for Walk; the four platform matrix jobs passed. Only the failed browser job was retried and passed on the same SHA. The initial failure and successful retry are both retained as evidence. The harness timing assertion should later be hardened with a bounded Playwright wait for timeline advancement and useful timeout diagnostics.
- PR #139 was reconciled with main using merge commit `8a73668c3918b04eea32659840830b038cc6ec54`, with parents `7dab22d30a04707017551b1fa44a847dbcc9ff2f` (PR branch before reconciliation) and `eb8e091b99480cf223824f4e0e14e2a089223e9a` (main). The merge preserves the PR's Windows trust work, incorporates the 12 Avatar Studio files, and combines the native Windows CI steps with the Avatar Studio browser-acceptance job.
- Exact reconciled PR #139 HEAD `8a73668c3918b04eea32659840830b038cc6ec54`: CI [#49554163783](https://github.com/AndreVazao/office-kit/actions/runs/49554163783) passed all five jobs (Ubuntu/Windows Node 22/26.13.1 and Avatar Studio browser acceptance); visual regression [#49554163728](https://github.com/AndreVazao/office-kit/actions/runs/49554163728) passed. Both Windows jobs passed the bootstrap/MSIX prototype, native WinTrust, CNG and Universal/DGM-MAT/VST portable bundle checks. The browser acceptance passed project save/open, privacy and invalid-import checks, GLB round-trip and external playback.
- PR #139 is open, Draft, mergeable, 177 commits ahead and 0 behind main. The branch is reconciled; exact-head CI/visual evidence above validates this merge commit. No merge to main was performed.
- Production/security gates remain open: #104 (installer/update/recovery), #110 (commercial publisher trust and provisioning), #140 (System32 provenance), and #141 (protected anti-replay high-water mark/TPM NV). The production resolver still derives SystemRoot/WINDIR from inherited environment; the GetSystemDirectoryW probe is not a trusted production launcher or authenticated handoff. Do not claim binary-planting prevention, TPM rollback resistance, commercial trust, physical-PC acceptance or production readiness.
- Universal remains backend-neutral; DGM-MAT and VST editions remain isolated. No VST/DGM-MAT backend repository, credentials, trust stores or main-branch settings were changed.


## 2026-12-15 — MSIX direct-launch boundary experiment and browser timing hardening

- Added `--direct-package-node-launch` to `OfficeKit.ProcessIdentityLab` and wired it into the MSIX package-activation test. The lab runs as an un-packaged same-user process and attempts `CreateProcessW` directly against the installed package-local `node.exe`. The child payload is a fixed inert timer; it does not start the Office Kit host.
- Observed on Windows Node 22 and 26.13.1: direct creation was denied with Win32 `ERROR_ACCESS_DENIED (5)`; the test records `directLaunchAllowed=false` and `packageIdentityStatus=not_started`. In the same CI job, Shell activation of the MSIX bootstrapper successfully launched package-local Node; the parent queried the exact child process handle and verified the expected package image path and package full name, then observed exit code 0.
- This is evidence that the tested MSIX/PICE package boundary blocks an un-packaged same-user process from directly creating its packaged Node runtime, while the declared Shell activation route works. It strengthens the prototype's OS activation boundary. It is not proof of a production host launcher, authenticated IPC, runtime tamper blocking across every install mode, commercial publisher trust, or physical-device acceptance.
- The Avatar Studio external GLB playback acceptance was also hardened: removed the fixed 650 ms sleep and now polls actual timeline advancement every 100 ms with a bounded 5-second timeout and diagnostics (selected clip, timeline state, clip time, play label and player status). This addresses repeated timing-sensitive failures seen on main and PR branch while preserving the requirement that every clip actually advances.
- Exact PR #139 HEAD `bfe17a912bdc84dd0ec234a311a676b887f00b78`: CI [#49558897631](https://github.com/AndreVazao/office-kit/actions/runs/49558897631) passed all five jobs (Ubuntu/Windows Node 22/26 and Avatar Studio browser acceptance); visual regression [#49558898173](https://github.com/AndreVazao/office-kit/actions/runs/49558898173) passed. The direct-launch result was independently read from both Windows job logs and was identical for Node 22 and Node 26.13.1.
- Current main remains `eb8e091b99480cf223824f4e0e14e2a089223e9a`. PR #139 remains Draft and unmerged. The branch was 190 commits ahead and 0 behind main at this checkpoint.
- Production gates remain: #104 installer/update/recovery, #110 commercial publisher trust/provisioning, #140 System32 provenance and production launcher/handoff, #141 protected anti-replay high-water mark/TPM NV. The production resolver still derives SystemRoot/WINDIR from inherited environment; the GetSystemDirectoryW probe and MSIX experiment are not yet a production trust root or authenticated host channel. Do not mark production-ready.
- Universal remains backend-neutral; DGM-MAT and VST editions remain isolated. No VST/DGM-MAT backend repositories, credentials, trust stores or main-branch settings were changed.
