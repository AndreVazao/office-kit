## Current global checkpoint — 2026-12-11 17:49 UTC

- **Main:** `027851c04ff1b23d239b90a06bfc4ef84aecf425`; no main changes were made in this checkpoint.
- **Repository governance:** the 2026-12-11 audit reports `main.protected=false`, protection disabled, required status-check enforcement off and no active ruleset. Issue #142 remains open. No administrative setting was changed; do not attempt direct-push probes.
- **PR #139:** exact audited code HEAD before this documentation checkpoint: `d2a4bbb70cafb9f4a1632a76d9100652ae9ac63a`; open, Draft, mergeable, 163 commits ahead and zero behind main. CI [#48303617833](https://github.com/AndreVazao/office-kit/actions/runs/48303617833) passed all four Ubuntu/Windows × Node 22/26.13.1 jobs. Visual regression [#48303617799](https://github.com/AndreVazao/office-kit/actions/runs/48303617799) passed on the same SHA. This documentation commit creates a new head; these checks must not be represented as validation of the new head until rerun.
- **Windows trust boundary:** issue #140 remains open. Production `windows-system-executable.mjs` still derives System32 from inherited `SystemRoot`/`WINDIR`; matching forged values remain possible. The .NET bootstrapper calls `GetSystemDirectoryW` but is a diagnostic probe only; it does not launch Node or establish authenticated IPC. The handoff parser is stateless, validates frame syntax/context only, and accepts an identical valid frame repeatedly. No authenticated sender/creator relationship or replay defense is implemented.
- **Anti-replay:** issue #141 remains open. The default monotonic anchor is unsupported; no TPM NV anchor or protected high-water mark exists. SQLite/WAL, `synchronous=FULL`, transactional journal and subprocess-crash tests do not establish physical power-loss safety or hardware rollback resistance. Physical TPM/power-loss acceptance remains pending.
- **Publisher/installer:** issues #104 and #110 remain open. No production installer/update path atomically provisions the installation CNG key and signed policy. Hosted CI uses ephemeral test certificates and does not establish commercial publisher trust, complete revocation behavior, runtime PICE tamper remediation or physical-PC acceptance.
- **Product boundary:** Universal remains backend-neutral. DGM-MAT and VST adapters/session/data roots remain separate. No backend repository, credential store, trust store, external infrastructure or Avatar Studio files were changed.
- **Decision:** keep PR #139 Draft and fail closed where publisher policy/trusted startup cannot be established. Do not merge on green CI alone. Next code milestone must prove a trusted OS-launched entry point and authenticated process handoff before wiring it into the production host; anti-replay and installer provisioning remain separate release gates.

# Office Kit — memória persistente do projeto

Última atualização: 2026-12-02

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

- **Main:** `027851c04ff1b23d239b90a06bfc4ef84aecf425`. Push CI [#45221372710](https://github.com/AndreVazao/office-kit/actions/runs/45221372710) and visual regression [#45221372578](https://github.com/AndreVazao/office-kit/actions/runs/45221372578) both passed on this exact SHA.
- **Repository inventory:** 94 branches, two open PRs (#139 and #108), and ten open issues (#57, #58, #104, #109, #110, #121, #124, #140, #141, #142).
- **PR #139 implementation code checkpoint:** `26dcb98a2abbe2143615dd2182e4e71ea9903eb1` (70 commits ahead, zero behind main at the last comparison) passed CI [#45834056733](https://github.com/AndreVazao/office-kit/actions/runs/45834056733) in all four Ubuntu/Windows Node 22/26.13.1 jobs and visual regression [#45834056699](https://github.com/AndreVazao/office-kit/actions/runs/45834056699) on that exact code SHA. The subsequent documentation-only refresh is a distinct PR head and must be validated independently; always fetch the live PR head from GitHub before merge decisions.
- **Windows Node 22 failure and correction:** previous head `02433ff2f836ec0842eadff22c7ac6045e97678f` had a real CI failure (427 passed, 10 skipped, 1 failed): test-only signer-certificate extraction timed out after 15 seconds. The test now uses the allowlisted absolute PowerShell path and sanitized process environment, a bounded 30-second timeout, and a dedicated Windows CI step outside aggregate-suite contention. The native test remains enabled and ran successfully on `26dcb98`; it was not removed or replaced by a fake.
- **Trusted bootstrap probe:** the .NET 8 project calls `GetSystemDirectoryW` and `GetCurrentPackageFullName`; Windows CI confirms that matching forged `SystemRoot`/`WINDIR` values do not change the OS-reported system directory. It is still a probe only: no signed MSIX activation, Package Integrity Enforcement, Node launch, authenticated parent/child IPC or production handoff exists. The production resolver remains environment-derived; #140 stays open.
- **Publisher-policy replay:** the default monotonic anchor provider remains unsupported; no TPM NV index or protected policy-version/hash high-water mark exists. #141 remains open and ordinary Windows startup must remain fail-closed.
- **PR #108:** exact head `fc20d1dce8d3d6182906e7a0386255686a72b406`; CI [#45792318835](https://github.com/AndreVazao/office-kit/actions/runs/45792318835) and visual [#45792318876](https://github.com/AndreVazao/office-kit/actions/runs/45792318876) passed on that exact SHA. Its branch is 225 commits ahead and 24 behind main; all ten changed files remain under `avatar-studio/`. Browser, likeness, deformation-stress and external GLB acceptance remain pending.
- **Repository governance:** the GitHub branch metadata endpoint currently reports `main.protected=false`. Issue #142 tracks PR-only protection and required current-head CI/visual checks. No repository rules, permissions or external infrastructure settings were changed.
- **Open production/governance gates:** #104 installer/host lifecycle; #109 durable licensing; #110 Authenticode policy lifecycle; #140 trusted System32/launcher boundary; #141 policy anti-replay; #142 main protection; #58 SQLite journal/TPM recovery; #57 live DGM-MAT session; #121 backend-enforced PAPER-only boundary; #124 private VST remote transport. Issues #129 and #130 are closed.
- Universal remains backend-neutral. DGM-MAT and VST keep separate host compositions, adapters, session/credential providers and data roots. Portable-bundle CI is not MSI/MSIX installation, live backend connectivity, physical-device acceptance or commercial release evidence.
- PR #139 remains Draft. Do not merge based on green CI alone: #104, #110, #140, #141 and physical-PC validation remain incomplete. No installer format has been selected and no TPM-backed anti-replay guarantee is claimed.

## Historical checkpoint global — 2026-11-23 (superseded by the 2026-11-26 checkpoint)
- Runtime/code baseline antes da PR documental #128: `68bb09ea21ff03d40c74bee49666ea34aa79fa6e`. A PR #128 foi squash-merged como `ea3d1d1bc56c1e2e218b8ea55c1b87b4a3517408` a partir do HEAD `55584dfee94a532a7a92724e3b0da99de80ea400`; CI #45200949378 e regressão visual #45200949448 passaram nesse HEAD exato. A PR alterou apenas os quatro documentos canónicos; o código/runtime não mudou desde o baseline `68bb09ea`.
- PR #127 (Universal backend discovery contract) está fechada como merged. HEAD final da PR: `21d91276fc7d8e0c1bf39294ea5adb5712e7d929`. CI #45191831553 e regressão visual #45191831480 passaram nesse SHA exato. O commit de integração do contrato foi `68bb09ea`; a PR documental #128 avançou a main para `ea3d1d1b` sem alterar código/runtime.
- A matriz CI passou em Linux e Windows com Node 22 e Node 26.13.1. Os jobs Windows executaram CNG, parser TPM e E2E dos bundles Universal, DGM-MAT e VST; os passos Windows foram corretamente ignorados nos jobs Linux.
- O contrato de descoberta é genérico e puro: não executa rede, HTTP, autenticação, importação dinâmica, comandos ou ativação. Recusa URLs com credenciais/query/fragment, exige HTTPS remoto e permite HTTP apenas em loopback. Capacidades são claims não confiáveis; a descoberta não concede permissões.
- A implementação atual é apenas o contrato/normalizador. Conectores reais de fontes, catálogo vivo, probes de leitura com consentimento e UX de seleção/ativação continuam pendentes.
- PR #108 permanece aberta em Draft e isolada em `avatar-studio/`, HEAD `fc20d1dce8d3d6182906e7a0386255686a72b406`. CI #45792318835 e visual #45792318876 passaram nesse SHA. A branch está 225 commits à frente e 24 atrás de main; o harness de browser ainda não foi executado e continuam pendentes a inspeção visual dos GLB, stress de deformação e aceitação externa. Não promover a PR nem declarar o Avatar Studio pronto.
- As PRs #118, #119, #120 e #122 integraram as fases 1, 2, 3 e 5a do cockpit VST. A Fase 4 continua bloqueada pela issue #121.
- Fronteira VST health/auth integrada pela PR #132 (`2dcfcb6d892ebdcf454855d736a3dc086df31869`): `GET /health` é público, não envia `X-Token` e uma falha pública não invalida a sessão privada. Issue #129 está fechada. O transporte remoto continua separado na issue #124.
- VST permanece loopback-only em `http://127.0.0.1:8765`. Tailscale/remote continua desativado até cumprir a issue #124; não aceitar URLs remotos arbitrários nem enviar owner token por HTTP LAN.
- PAPER controls continuam desativados. Não encaminhar start/pause/resume/stop através de `/assistant/message`; a issue #121 exige uma garantia PAPER-only atómica no backend.
- Issues abertas de produção/governance acompanhadas: #57, #58, #104, #109, #110, #121, #124, #140 (trusted Windows system-root/launcher), #141 (publisher-policy anti-replay) e #142 (main branch protection). Issues #129 e #130 foram fechadas após PRs #132 e #133.

## VST cockpit integration — 2026-11-22
- Runtime/code baseline: `68bb09ea21ff03d40c74bee49666ea34aa79fa6e` (inclui o contrato Universal de descoberta da PR #127; a PR documental #128 não alterou código).
- PR #118 integrated authenticated read-only cockpit endpoints and memory-only VST session token.
- PR #119 integrated the restricted authenticated `POST /assistant/message` bridge, backend request IDs, permission distinction and unknown-outcome reconciliation.
- PR #120 integrated real research queue task normalization and department evidence availability. Task progress is shown only if supplied by VST; agent inventory remains explicitly unavailable.
- Issue #121 blocks PAPER controls: the current VST API does not guarantee an atomic PAPER-only boundary for all start/pause/resume/stop operations. Office Kit must not invoke these routes or route controls through assistant messages.
- PR #122 merged as `ee3540c05ccf3f00478b8f2c67f9133c1a80ab42` from final HEAD `48114a47a113bd53b75aa2a2c061d0362db1a0f2`; CI #45064563249 and visual regression #45064563221 passed. VST host diagnostics use the OfficeHealthRecoveryEngine; recovery reconnects only the local adapter and requires a fresh synchronized observer snapshot. It must not restart VST, renew credentials, write to backend or retry after authentication rejection.
- Public health/auth separation is integrated by PR #132: `/health` is public and omits the private token; public failures cannot reject the private session. Issue #129 is closed. Live VST and physical-PC E2E remain pending.
- VST backend, DGM-MAT, Universal and Avatar Studio are not modified by the VST integration. LAN/Tailscale and live E2E remain pending.


## Produto e invariantes
- Office Kit é genérico e backend-independent; não pode depender de Sovereign Trader, DGM-MAT, Vercel ou Tailscale no core.
- Instalação local-first e privada por omissão. Cada cliente/organização mantém dados, configuração, identidade e armazenamento próprios.
- Federação é opcional e só ocorre entre nós explicitamente autorizados da mesma organização.
- Descoberta automática não é autorização. Um peer descoberto nunca recebe acesso operacional sem identidade criptográfica verificada e aprovação.
- O utilizador não deve configurar IPs, portas ou DNS. Onboarding deve ser guiado; consentimento/login de terceiros continua explícito.
- Separar descoberta (LAN/mDNS, overlay, diretório/rendezvous) de transporte (overlay privado, ligação direta ou relay dedicado).
- Tailscale é provider opcional; usar instalação já autenticada/MagicDNS quando disponível. Nunca embutir chaves/segredos administrativos ou alterar tailnet sem consentimento.
- Vercel pode alojar portal/API/diretório e leases curtas, mas não é VPN nem relay genérico. Serviço de rendezvous não transporta por si só o tráfego peer-to-peer.
- Sem Internet ou transporte, cada nó continua local e os estados remotos ficam stale/disconnected.
- Backend local continua autoritativo; a cidade virtual é uma projeção agregada. Animações não confirmam transferências operacionais.

## Estado Git
- PR #14 foi squash-merged em 2026-11-03 após CI e regressão visual concluírem com sucesso no HEAD final 04dd35c60f71e9567035940758f9412ccf31dc60.
- Merge commit: 0096a19c541e7ac3354934652bb8d0a22d4a1e7f.
- PR #15 foi squash-merged em 2026-11-03 após CI e regressão visual concluírem com sucesso no HEAD 30e6727aae66e8aef0ba295c745be00a53d6472f.
- Merge commit: bffe8f06b169ca484e66385d452b9ad831eb2b9e.
- PR #16 feat/node-identity-security foi squash-merged após CI e regressão visual passarem no HEAD 08b146cd39dbd02944d272a43756c15a2db43352.
- Merge SHA do PR #16: 56be1b0bebdbcf5d42ede6445f18496019521b55.
- PR #17 `docs: define production secure node storage requirements` foi squash-merged em 2026-11-03; merge SHA `e31bccafa4223689c44b1cb25faa0bd250798b53`.
- `main` foi validada em 2026-11-07 no squash merge `2d9c4cbcdeeddcfa718d736ef3a04ce9f39b44ab` do PR #41; CI e regressão visual pós-merge passaram nesse SHA.
- PR #42 `feat/identity-algorithm-agility` foi squash-merged em 2026-11-07; merge SHA `5212c3044bf890cc924180c6030012d55647d5f9`. `main` ficou nesse HEAD e CI/visual pós-merge passaram.
- PR #16 adicionou NodeIdentityManager, prova Ed25519 de posse, rotação/revogação e testes; provider efémero continua exclusivo de testes.
- `docs/SECURE_STORAGE.md` especifica persistência segura por plataforma; continua a ser especificação, não um provider implementado.

## Implementado e integrado — contratos de federação v1
- Contratos abstratos DiscoveryProvider, PrivateTransportProvider, OrganizationDirectoryProvider.
- Validação de descriptor público de nó: organizationId, nodeId, fingerprint SHA-256, protocolVersion e capabilities.
- Validação de hints LAN/Tailscale/HTTPS/relay com HTTPS obrigatório para endpoints remotos.
- Leases de descoberta com origem permitida, validade máxima configurável (120 s por omissão), expiração e hints únicos.
- Envelope de evento de federação schema v1 com identidade do nó, sessão, sequência, timestamp e payload.
- Testes unitários para validação, rejeições e interfaces abstratas.

## Implementado e integrado — identidade criptográfica (PR #16)
- NodeIdentityManager com identidade Ed25519 por nó, fingerprint SHA-256, desafios nonce com validade máxima de 60 segundos, assinatura e verificação de prova de posse, rotação e revogação.
- Fronteira NodeKeyStoreProvider e metadataStore injetável; EphemeralEd25519KeyStore serve apenas para testes/sessões efémeras e NÃO é armazenamento persistente de produção.
- Testes cobrem criação, escopo, prova/tampering/expiração, rotação e revogação. O CI e regressão visual do PR #16 passaram no HEAD final antes do merge.

## Incremento local em curso — 2026-11-03
- Branch local: `feat/identity-storage-lifecycle`; ainda não publicada nem aberta em PR.
- `NodeIdentityManager` passou a exigir `NodeKeyStoreProvider.hasKey/getCapabilities` e `metadataStore.compareAndSet` com revisão monotónica; rejeita providers efémeros e chaves privadas exportáveis fora do opt-in explícito de testes.
- Criação limpa a nova chave se a gravação de metadados falhar; rotação muda primeiro a identidade ativa e mantém IDs de chaves antigas pendentes até limpeza; revogação grava o tombstone antes de apagar a chave.
- `reconcile()` retoma limpezas pendentes e marca uma chave ativa ausente como `identity_unavailable`, sem regeneração silenciosa. Inclui compatibilidade com metadados antigos sem campo `revision`.
- Testes de identidade: 14/14 aprovados. Suite completa local `npm run check`: 95/95 aprovados; `git diff --check` limpo. CI e regressão visual desta branch ainda não executados.

## Não implementado
- Keystore de produção integrado ao armazenamento seguro do sistema operativo/browser e metadataStore persistente.
- Autenticação mútua, convite/aprovação de peers e autorização granular após a prova de posse já implementada.
- Descoberta LAN/mDNS real.
- Integração Tailscale real ou deteção do daemon/CLI.
- Diretório/rendezvous HTTP e deploy Vercel ou alternativo.
- Transporte P2P, relay e sincronização.
- UI de onboarding, cidade agregada e federação multi-computador.
- Avatar Studio, geração por fotografia, instalador de renderers adaptativos e renderer 3D avançado.

## Próximos passos
1. Validar o endurecimento do ciclo de vida de identidade na branch `feat/identity-storage-lifecycle` com a suite completa, CI e regressão visual antes de abrir/mergear PR.
2. Implementar primeiro um provider persistente de keystore e metadata store para Windows, sem exportar chaves privadas; nunca usar o provider efémero em produção.
3. Definir convite de organização e protocolo de aprovação com expiração, nonce, proteção replay e autorização granular.
4. Implementar primeiro provider LAN/mDNS atrás dos contratos e sem aceitar automaticamente peers.
5. Implementar provider Tailscale opcional, read-only para deteção inicial, sem gerir credenciais.
6. Definir API rendezvous HTTPS com leases curtas e metadados mínimos; adaptar para Vercel ou self-host sem acoplamento ao core.
7. Implementar transporte privado e só depois agregar snapshots/eventos na cidade virtual.
8. Manter documentação Architecture, Roadmap, Implementation Status e esta memória sincronizadas em cada PR.

## Regra de comunicação
Nunca declarar funcionalidade implementada, testada, publicada ou merged sem confirmação objetiva no GitHub e/ou execução de testes no SHA referido.


### Registo de validação PR #16
- Primeira execução CI falhou em cinco testes devido a `Crypto.randomUUID` ter sido passado como método desligado do respetivo receiver (`ERR_INVALID_THIS`).
- Corrigido o provider e fixture de teste para invocar `randomUUID()` através da instância Crypto.
- Regressão visual passou na primeira execução; CI foi corrigido e aguarda nova execução no HEAD `0681e2ccfb83f96cd2b9f91a45085539cbe0032c`.


## Decisão de produto — três edições no mesmo core (2026-11-04)
- Universal: edição pública genérica, backend-independent e sem dependências de DGM-MAT/VST.
- DGM-MAT: edição pessoal para a instalação ligada ao backend DGM-MAT, com adaptador próprio.
- VST: edição pessoal para a instalação ligada ao VazaoSovereignTrader, com adaptador próprio.
- As três usam o mesmo core; DGM-MAT e VST são instalações distintas com IDs/namespaces, configurações, credenciais, dados e memória isolados.
- A edição Universal não contém allowlist de adaptadores pessoais. A edição DGM-MAT permite `dgm-mat`; VST permite `vazao-sovereign-trader`.
- Perfis nunca fazem auto-connect. O proprietário configura e autoriza a ligação; modo inicial read-only.
- Branch ativa: `feat/product-editions-profiles`; implementação inicial em `packages/scene-engine/src/product-profile.mjs` e testes em `packages/scene-engine/test/product-profile.test.mjs`.
- Limite na fase inicial de perfis (2026-11-04; parcialmente supersedido por PRs posteriores): os perfis/allowlists/namespaces eram apenas contratos. Desde então foram integrados o adaptador DGM-MAT read-only, a composição Windows DGM-MAT e o CNG Secret Vault. Instaladores comerciais, live E2E DGM-MAT/VST e keystores equivalentes fora de Windows continuam pendentes.

- `docs/PERSONAL_BACKEND_ADAPTERS.md` mapeia rotas de leitura e autenticação reais encontradas nos repos DGM-MAT e VST. Regista que DGM-MAT usa sessões bearer curtas e bootstrap apenas loopback (pairing remoto separado), enquanto VST protege `/status` e diagnósticos com token local e o shell documenta `X-Token`. WebSockets DGM-MAT atualmente sem autenticação não serão usados. Nenhum dos dois adaptadores foi ainda implementado; primeira fase será GET-only/read-only.


## Workflows de build por edição — 2026-11-04
- Adicionados três pipelines separados: Universal, DGM-MAT e VST, no branch `feat/product-editions-profiles` / PR #19.
- Os pipelines usam exclusivamente `workflow_dispatch`, com concorrência serializada por edição e sem cancelamento de execução em curso. Não há gatilho automático por push, PR, schedule ou release.
- Todos validam o core com `npm run check`, executam `scripts/build-edition.mjs` para o perfil específico e publicam `edition-manifest.json` + pacote `npm pack` como artifact de 14 dias.
- Os manifests não incluem credenciais, installationId nem storageNamespace reais; esses valores serão provisionados por instalação.
- Os artifacts atuais são pacotes de código-fonte perfilados, não instaladores nativos nem adaptadores backend funcionais.
- A política é disparar os builds manualmente apenas em marcos de desenvolvimento, antes de validar uma edição ou preparar um artifact para teste. Não os executar em cada commit.
- Corrigido no branch o teste `product-profile.test.mjs` que continha caracteres `\
` literais e provocava SyntaxError na CI anterior.


## DGM-MAT adapter — incremento 2026-11-04
- Branch ativo: `feat/dgmat-readonly-adapter`, criado a partir do merge `d0471453dfa890b83cd67acb0a83360c36cd9319` do PR #19.
- Primeiro adaptador em `packages/scene-engine/src/dgmat-readonly-adapter.mjs`, API v1, `read_state` apenas. Loopback HTTP only; GET allowlist `/runtime/status` apenas; token de sessão fornecido por provider injetado; timeout, `no-store`, redirect error, polling serializado e sem escrita.
- O adaptador não acede ao bootstrap token do DGM-MAT, não inicia sessões, não faz pairing e não persiste tokens. Host secure-session provider ainda por implementar.
- A rota `/runtime/status` atual não oferece source timestamp/watermark de sincronização verificável. O snapshot é deliberadamente `synchronizing` e não confirma atividade de agentes/tarefas. Não contornar esta limitação com timestamps locais.
- Testes em `packages/scene-engine/test/dgmat-readonly-adapter.test.mjs`. CI/visual PR ainda pendentes; live E2E aguarda PC/keystore/provider.
- Próxima prioridade naquela fase: concluir o adaptador e integrar provider seguro. O hardening foi posteriormente integrado na PR #62 e a composição CNG/host DGM-MAT na PR #72. A freshness watermark continua sem valor operacional confirmado; o adaptador permanece synchronizing/unverified até validação live.


## DGM-MAT endpoint security hardening — 2026-11-04
- PR #20 merged (`6c5f8ed088741dacc667c96775f7806edb10500d`): initial read-only DGM-MAT adapter.
- PR #21 branch `fix/dgmat-loopback-endpoint-hardening`: restrict endpoint to HTTP loopback port 8181 and root URL only; remove unused health route from allowlist; add tests for alternate ports, paths, query, credentials and HTTPS.
- The session provider/OS keystore and authoritative source freshness contract remain outstanding. No live PC E2E claim.


## DGM-MAT local session provider — 2026-11-04
- New branch `feat/dgmat-local-session-provider` implements `DgmMatLocalSessionProvider` for the documented `POST /auth/session` contract.
- Bootstrap credential is supplied by an injected host keystore provider, used only for loopback exchange, and never cached by Office Kit; access token remains memory-only and is refreshed before expiry.
- 401/403 from the read-only adapter invalidates the injected session cache. Added unit tests for endpoint restrictions, request contract, concurrent exchange, expiry, invalidation and fail-closed responses.
- Nota histórica supersedida pela PR #72: o Windows CNG Secret Vault e a composição DGM-MAT-only foram integrados e passaram CI nativo Windows. Live DGM-MAT E2E e validação no PC físico continuam pendentes; não declarar a ligação operacional.


## Comercialização e licenças — 2026-11-04
- PR em desenvolvimento: `feat/offline-commercial-licensing`.
- Core passa a definir entitlement versionado, edição/plano, features, validade UTC, licença perpétua (`expiresAt: null`), limite de instalações e envelope Ed25519.
- Verificação de assinatura é injetada pelo host e deve usar chave pública confiável/pinned; a chave privada nunca pertence ao cliente nem ao repositório.
- Limites de postos exigem registry persistente e atómico no host. Contadores enviados pela UI não são autoridade.
- Modelo comercial proposto: Personal 1 instalação, Small Team até 10, Business até 50, Enterprise por volume negociado; compra perpétua com política explícita de updates/suporte. Serviços geridos podem ser recorrentes e separados.
- Assinatura Android/Windows é distinta da assinatura de licença. AAB + Play App Signing para Google Play; Authenticode para Windows. Não existem ainda apps nativas, chaves de produção, pipeline de signing, checkout, emissão de licenças ou billing.
- PR #22 integrada no merge `69946aaa01f22ab243dd0b785dd1dff5b190c2f5` após CI e visual regression verdes no HEAD `0558cf75206a012b3510807a6f38c545b597edb4`.


## Ativação de licenças — 2026-11-05
- Branch `feat/license-activation-registry`: `LicenseActivationRegistry` adiciona ativação idempotente, limite de instalações dentro de transação atómica, desativação idempotente e listagem sem expor fingerprint de hardware.
- O store de produção tem de oferecer transação durável, atómica e serializável por licença, partilhada entre processos/máquinas. O store em memória existe apenas nos testes; não é adequado para produção.
- Identidade da máquina é representada por installationId opaco e SHA-256 fingerprint; nunca recolher serials/MAC/raw hardware IDs. A ativação multi-PC não funciona offline sem autoridade/registry partilhado.
- Endurecido parsing de datas UTC da licença para rejeitar datas impossíveis e anos bissextos incorretos.
- PR #23 integrada em `b148721e83ecad67224bf5f9dce8e79b05c6afa2`; CI e visual regression verdes no HEAD `97956d8be622870eca9632c625efacd5a72547fc`.
- Continua em falta: store persistente de produção, providers nativos Windows/Android, serviço emissor de licenças, checkout e aplicações instaláveis.


## SQLite real — integração inicial em curso (2026-11-07)
- PR #27 `feat/sqlite-activation-store-boundary` foi integrada após CI e regressão visual verdes no HEAD `f9ed10688eebc37bee2106f5bb5f25592d8d2530`; merge commit `e69fa502e62ab6c15ed489a3542faed03c1db026`.
- PR #28 `fix/sqlite-noop-write-semantics` foi integrada após CI e regressão visual verdes no HEAD `b929dfc6099dcd4cfef1f30cc4dc88f6eb242320`; merge commit `02888d49fe372975245f7dbfaa4ee4d38eabc4b5`.
- PR #29 `fix/sqlite-mutation-detection` foi integrada após CI e regressão visual verdes no HEAD `58e386d4fb2e8bcb4f75157cc03ceef33df252df`; merge commit `57084a20d18482fbec08148622672add68ee773e`.
- A store SQLite agora deteta alterações por comparação de snapshots JSON antes/depois, incluindo mutações in-place, e evita UPSERT em transações sem alterações.
- Branch ativa: `test/real-sqlite-driver-integration`. Adiciona testes de integração com `node:sqlite` real em ficheiro temporário: persistência após fechar/reabrir conexão, mutação in-place e rollback de estado inválido.
- CI passa a usar Node.js 22 para executar os testes reais `node:sqlite`. O core mantém `engines.node >=20`; nos runtimes sem `node:sqlite`, apenas estes testes de integração são ignorados. A regressão visual continua independente.
- Estes testes ainda aguardam CI. Não demonstram ainda concorrência entre processos, crash recovery, encriptação/ACLs do sistema operativo, backups, nem provider nativo de produção.
- Próximo passo após validação: endurecer persistência e identidade por plataforma, começando por Windows, e integrar o host nativo; não declarar o produto instalável enquanto esse host e os instaladores não existirem.


## SQLite integration validation — atualização 2026-11-07
- PR #30 `test: validate activation persistence with real SQLite` integrada em `907b6a9b5ebead7aba116c8dcd40c982e5d0372c`, após CI e regressão visual verdes no HEAD `1b9cd9665edf59feffc59465f2223136901eab3c`.
- PR #31 `test: cover SQLite multi-connection locking` integrada em `54c4401dfd89573f4092d59bbfc4a9ecdcdda5e2`; CI e regressão visual verdes no HEAD `5db6a11822cc200ad02d3745cc992dc84af2a7eb`.
- PR #32 `test: verify SQLite locking across processes` integrada em `da10294556fc51bc1a23caa0b8f85e78fbd38ac3`; CI e regressão visual verdes no HEAD `25107e411c940cf443de1e969d0334b4473b4d11`.
- A integração usa o motor SQLite real de `node:sqlite` em ficheiros temporários. O adaptador de teste aproxima a API `transaction().immediate()`; não é um teste do driver better-sqlite3 nem de um host nativo.
- Os testes provam persistência após reabrir a base, rollback de estado inválido, bloqueio entre conexões e exclusão de escritores em processos Node.js separados. Não provam crash/power-loss recovery, ACL/encriptação do SO, backup/restore ou keystore nativo.


## Persistência de metadados de identidade — 2026-11-07
- PR #33 `feat: persist node identity metadata in SQLite` integrada em `10f386081118c0951ac23deeeedba5b83af1156e`.
- HEAD validado da PR: `737adf3aeeea804a278d60dd81792226f5adbea3`; CI e regressão visual passaram nesse SHA. CI e regressão visual de push também passaram no merge commit `10f386081118c0951ac23deeeedba5b83af1156e`.
- `SqliteNodeIdentityMetadataStore` persiste apenas metadados públicos e handles opacos, com isolamento por `installationId`, transação imediata, compare-and-set monotónico e rejeição de JSON/revisões/scope inconsistentes. Chaves privadas não são guardadas na base.
- O host continua responsável pelo driver e ficheiro SQLite, ACLs, cifragem, backup e keystore do sistema operativo.
- PR #36 integrada por squash em `e68e9ee434ab9a6af7b0a6e9b73de318da4065c1`; HEAD final validado `4a95875df759c7df37701568a5910bd7abb62125`, CI run `42381571495` e visual run `42381571523` ambos verdes. A suite usa import dinâmico de `node:sqlite` e mantém Node 20 suportado, ignorando apenas os testes que exigem o módulo ausente. O teste de lifecycle usa `EphemeralEd25519KeyStore` no mesmo processo; não prova persistência de chaves após reinício do processo/SO.


## SQLite identity lifecycle integration — 2026-11-07
- PR #33 integrada: HEAD `737adf3aeeea804a278d60dd81792226f5adbea3`; CI e regressão visual passaram no mesmo SHA; merge `10f386081118c0951ac23deeeedba5b83af1156e`.
- `SqliteNodeIdentityMetadataStore` persiste metadados públicos e handles opacos, com isolamento por installationId e CAS revisionado. Chaves privadas nunca entram na base.
- O teste de ciclo de vida cobre reabertura da DB e recriação do manager ao longo de create/prove/rotate/reconcile/revoke. O keystore de teste é efémero e partilhado no mesmo processo; não simula reinício do SO nem prova keystore persistente.


## SQLite crash recovery — 2026-11-07
- Branch `test/sqlite-node-identity-crash-recovery` acrescenta teste com SQLite real em WAL: processo filho executa a atualização dos metadados dentro de transação imediata e é terminado antes do commit.
- Após reabertura, o teste exige que o último estado confirmado permaneça, que a escrita não confirmada desapareça e que `PRAGMA integrity_check` seja `ok`.
- PR #37 integrada por squash em `9cc92f3ed6be21d1140ce9fe76f843d5186fc9b4`; CI run `42382078748` e visual run `42382078743` passaram no HEAD `6b99b093a0912d705cea551f8bcf3e020ef584ab`. É evidência de recuperação após terminação do processo, não de power-loss físico, falha do armazenamento, backup/restore, ACLs ou cifragem.


## 2026-11-07 — proteção contra replay da identidade
- PR em desenvolvimento: `feat/identity-challenge-replay-protection-v2`.
- `NodeIdentityManager.provePossession()` consome cada nonce antes de assinar e rejeita reutilização.
- `SqliteNodeIdentityChallengeStore` oferece consumo atómico entre processos; `InMemoryNodeIdentityChallengeStore` é apenas efémero.
- Configuração com keystore persistente exige challenge store persistente.
- O verificador remoto continua responsável por aceitar cada challenge uma única vez do seu lado. Não declarar segurança de federação completa com esta proteção isolada.


## CI Windows/Linux — 2026-11-07
- Branch `ci/validate-sqlite-on-windows-v2` acrescenta runner `windows-latest` à suite Node.js 22, mantendo `ubuntu-latest`.
- A primeira execução Windows expôs uma conversão incorreta de file URL no teste multi-processo SQLite: o caminho resultava em `D:\\D:\\...`. Corrigido com `new URL(...).href`.
- Primeiro HEAD corrigido do PR #41 (`f8e84462e4c7533b22a528bbeb4a50f7ebf1f40b`): CI run `42383194963` passou em Linux e Windows; visual run `42383194951` passou e gerou artifact `13578905427`. O crash recovery e o locking multi-processo passaram nos dois sistemas após a correção do file URL. Esta evidência é histórica desse SHA; o HEAD final após atualizações documentais tem de voltar a passar antes do merge.
- CI Windows não substitui hardware físico, host/instalador, CNG/DPAPI, ACLs ou assinatura.


## Atualização de 2026-11-07 — validação Windows e agilidade de algoritmo
- PR #41 ci/validate-sqlite-on-windows-v2 foi squash-merged após revalidação imediata do HEAD afbae1a07730509175c3e1d9742d76e4019e12a2: CI run 42383828000 passou em windows-latest e ubuntu-latest, e regressão visual run 42383827922 passou. Cada runner executou 147 testes, com 147 pass, 0 fail e 0 skipped; os testes incluíram SQLite real, writers/processos independentes e WAL crash recovery. Artifact visual 13578343670 contém seis capturas desktop/landscape/portrait, com e sem chat.
- Squash merge SHA de PR #41: 2d9c4cbcdeeddcfa718d736ef3a04ce9f39b44ab. Após o merge, CI run 42383940775 e visual run 42383940809 passaram no próprio SHA de main.
- Inspeção manual das capturas: layout e painel de chat renderizam nos três viewports; o edifício continua pequeno na vista geral portrait e os avatares permanecem placeholders CSS. Não é regressão introduzida por PR #41 e continua como dívida visual.
- O CI Windows é runner nativo Windows, não teste de instalação/desinstalação numa máquina física. SQLite Node continua a emitir aviso de funcionalidade experimental; actions/checkout e setup-node emitem aviso de runtime Node 20 deprecado.
- PR #42 foi squash-merged após CI run `42384699834` e visual run `42384699857` passarem no HEAD `650e63a417dfca36483d20bdbde2d945542ee1b2`. Os dois runners executaram 150/150 testes, 0 falhas e 0 skips; o teste adicional confirma que metadados legados sem algoritmo continuam Ed25519 e não migram silenciosamente para P-256. Merge SHA `5212c3044bf890cc924180c6030012d55647d5f9`; CI pós-merge `42384818786` e visual pós-merge `42384818767` passaram no mesmo SHA de main. EphemeralP256KeyStore continua apenas para testes; nenhum provider persistente nativo foi implementado.
- PR #25 feat/adapter-runtime-bridge permanece draft e divergiu de main (7 commits ahead, 25 behind no último compare). O seu AdapterRuntimeBridge parece sobreposto pelo AdapterGateway já integrado; não fazer merge direto. Reconciliar o comportamento único e os testes antes de decidir fechar ou recuperar a branch.
- Universal continua sem dependência obrigatória de DGM-MAT/VST. Os perfis DGM-MAT e VST mantêm allowlists e namespaces próprios; o adaptador DGM-MAT existe em modo read-only e o adaptador VST concreto continua por implementar.


## Atualização de 2026-11-07 — provider CNG Windows integrado
- Branch `feat/windows-cng-p256-keystore` parte do main `007e3a73370a4e78f03ffba0013852e113c9a8c1` após PR #43.
- Implementação em curso: helper .NET com Microsoft Software Key Storage Provider, `CngExportPolicies.None`, ECDSA P-256, key names delimitados por installation ID e provider Node com bridge por processo.
- PR #44 integrada por squash em `6d9d8498a5e965e18eb6edf221bebb8b5f2bf8df`. HEAD final `e04c9a4a9e00a5d39b9c1aa982186403dfed1877`: CI `42420915287` verde em Windows/Linux e visual `42420915296` verde no mesmo SHA. O job Windows publicou o helper e passou na integração CNG persistente entre processos, export refusal, sign/verify, delete e isolamento de instalações. Pós-merge main CI `42421035235` e visual `42421035019` também verdes.
- O provider declara software/OS-protected e `hardwareBacked=false`; não o confundir com TPM. SQLite metadata/challenge store continua separado e fornecido pelo host.


## 2026-11-07 — isolamento do provider CNG por plataforma
- A primeira regressão visual da PR #44 expôs que exportar `WindowsCngP256KeyStore` pelo `scene-engine/src/index.mjs` contaminava o browser com módulos Node (`child_process`, `crypto`, `path`), impedindo o carregamento do escritório.
- Corrigido: provider Windows é exportado apenas por `scene-engine/src/windows.mjs`; o índice genérico permanece browser-safe. A alteração deve ser validada novamente em CI e regressão visual no mesmo HEAD.
- O runner Windows já compilou o helper CNG e passou no teste de persistência entre processos, assinatura/verificação, recusa de exportação e isolamento entre instalações no HEAD anterior `1f4c1b78bb74bab823e527b746def53cf36c4035`. Não confundir com validação física no PC do utilizador.


## 2026-11-07 — recuperação de trabalho antigo de Adapter Runtime Bridge
- Branch de recuperação: `feat/recover-adapter-runtime-bridge-hardening`.
- A branch antiga `feat/adapter-runtime-bridge` continha 7 commits exclusivos, mas PR #25 estava em draft, apontava para base de recuperação antiga e não era mergeável. PR #10 anterior também estava encerrada sem merge.
- Em vez de duplicar `AdapterRuntimeBridge`, foram portados para o `AdapterGateway` existente os comportamentos de segurança que faltavam: buffer limitado de eventos durante startup, sequência contígua, sessão fixa, fail-closed para lacunas/troca de sessão/eventos incrementais não suportados, cleanup em erro e reset no reconnect.
- PR #44 integrada em `6d9d8498a5e965e18eb6edf221bebb8b5f2bf8df`: CNG Windows nativo validado em runner Windows, provider isolado em `windows.mjs`, índice genérico/browser safe. Próximo incremento ativo é recuperação do gateway.


### Windows identity runtime factory — validação PR #46
- PR #46 adiciona `createWindowsNodeIdentityRuntime`, exportada exclusivamente por `packages/scene-engine/src/windows.mjs`. O entrypoint genérico/browser mantém-se livre de imports nativos Node.
- HEAD validado: `77669de98b42bdc6bcf1d866797cc6ef1a066707`. CI `42483528564` passou em Linux/Windows; no runner Windows foram publicados o helper .NET e executados com sucesso os testes CNG e runtime identity (1/1 cada). Regressão visual `42483528517` passou no mesmo SHA e gerou seis capturas (artifact `13618816020`), sem erros de browser.
- A integração cobre create/prove, fecho/reabertura SQLite, recriação do manager, persistência da identidade, replay rejection e revoke. A persistência CNG entre processos helper foi validada separadamente na PR #44. Não foi testado restart do processo host nem do sistema.
- O host continua dono da conexão/ficheiro SQLite, ACLs, cifragem, backups, instalação do helper e lifecycle. O Microsoft Software KSP é OS-protected/software-backed, nunca declarar TPM/hardware-backed.
- Próximo bloqueio: construir o host/launcher Windows e instalador, definir ACL/backup/restore, validar instalação/desinstalação e executar teste no PC físico. Providers macOS, Linux, Android e browser persistente continuam pendentes.


### Windows runtime integration contract
- The Windows runtime factory is composed and exported only from `windows.mjs`. The host owns the SQLite connection, per-installation database path, ACLs, helper signature/trust, backups, shutdown and uninstall retention choice.
- `docs/WINDOWS_NATIVE_RUNTIME_INTEGRATION.md` records the host lifecycle and security boundary. The native test now includes rotation and old-key cleanup across database reopen.
- CNG Software KSP remains OS-protected, not TPM-backed. Desktop launcher/installer and physical-PC validation remain outstanding.


### Windows identity rotation — PR #48
- PR #48 acrescenta rotação real ao teste composto CNG + SQLite: valida nova geração/keyId/fingerprint, remoção da chave antiga, persistência após reabrir a base, prova com a nova chave, replay rejection da challenge anterior, revoke e reconciliação após nova reabertura.
- Code HEAD `1b856195ada69de5fbb0ab64b7c82d736aafdacb`: CI `42484745984` passou em Linux/Windows; integração Windows explícita 1/1. Visual `42484745951` passou, seis screenshots no artifact `13618319943`, sem erros de browser.
- O novo `docs/WINDOWS_NATIVE_RUNTIME_INTEGRATION.md` define a fronteira do futuro host: startup/reconcile, health, SQLite/ACL, trust do helper, shutdown e política explícita de retenção no uninstall. Não é um host instalado.
- Próximo bloqueio: implementar launcher/host e instalador, testar cleanup interrompido, ACL/assinatura/backup/restore, upgrade/uninstall e PC físico. Não declarar o produto pronto.


### Windows cleanup recovery — PR #50
- PR #50 testa dois caminhos de falha: delete da chave antiga falha após commit de rotação; delete da chave ativa falha depois de gravar o tombstone de revoke. Em ambos os casos, SQLite é fechada/reaberta, o manager é recriado e `reconcile()` recupera o estado com o helper CNG real.
- Code HEAD `2d62835a4e2e58187205b523b4b4bb27feb21155`: CI `42485145796` passou em Linux/Windows; no runner Windows, 2/2 cenários compostos e o teste CNG 1/1 passaram. Visual `42485145823` passou com seis capturas e sem erros de browser.
- As falhas são injetadas no método do provider; não provam falha real de ACL, disco, CNG/OS, perda de energia ou restart do host. Continuam pendentes launcher/installer, ACL/backup/restore e validação física.

### Windows local host runtime — incremento em desenvolvimento
- Branch `feat/windows-native-host-lifecycle-v2` cria o primeiro composition root local Windows: diretório privado, ACL por SID, installation ID persistente, lock de processo, SQLite WAL/FULL, verificação Authenticode do helper, factory CNG+SQLite, reconcile e health.
- O CLI oferece apenas ações locais explícitas: health/create/rotate/revoke; startup não cria identidade nem abre rede.
- Testes automatizados usam SQLite real e injeção para runtime/ACL/trust. Não equivalem a validar ACLs do Windows, certificado de distribuição ou PC físico.
- Bloqueio para execução real: helper CNG precisa de assinatura Authenticode confiável; o artefacto CI ainda não está assinado. Sem MSI/MSIX, assinatura de release, upgrade/rollback e backup/restore, não declarar instalável.

### Windows host ACL/trust integration — em validação
- Branch `test/windows-host-acl-integration` acrescenta teste nativo Windows com SID do utilizador real, ACLs verificadas por `icacls` e icacls para diretórios e ficheiros de dados.
- Inclui teste real de rejeição Authenticode para helper sem assinatura; o cenário ACL injeta somente a confiança do helper.
- Aguardam-se CI e regressão visual no mesmo HEAD; PC físico e release assinada continuam pendentes.

- A validação real no Windows detetou e corrigiu uma falha na ACL: permissões herdáveis são usadas apenas em diretórios; ficheiros recebem permissões diretas. Aguardam-se novos resultados CI no HEAD atualizado.

### Windows host startup reconciliation — em validação
- Branch `fix/windows-host-startup-reconcile` garante reconcile antes de mutações. `host.ready` é aguardado pelo CLI e pelas operações manager; erro de recovery bloqueia mutações e não deixa DB/lock abertos.
- Testes verificam ordem e fail-closed. CI/visual no HEAD final ainda pendentes.

- A reconciliação de startup não basta apenas terminar sem exceção: só `empty`, `active` e `revoked` autorizam mutações. `cleanup_pending` mantém health degraded, oculta identidade e bloqueia create/rotate/revoke.

### Portable Windows bundle — em desenvolvimento
- Branch `feat/windows-portable-host-bundle` adiciona builder PowerShell e teste end-to-end no runner Windows. O pacote inclui node.exe, scene-engine, windows-host e helper CNG.
- CI usa certificado efémero Code Signing, confia-o apenas no runner, assina o helper e testa create/reopen/rotate/revoke em processos separados.
- Não é release assinada para utilizadores nem MSI/MSIX; signing comercial, instalação, upgrade/uninstall e PC físico continuam pendentes.
## Decisões de produto — diagnóstico, recuperação e simulação social adaptativa (2026-11-09)

### Office Health & Recovery Engine
- O Office Kit deve diagnosticar falhas de comunicação separando runtime do Office Kit, adaptador, transporte/rede e backend.
- Os diagnósticos distinguem causa confirmada, causa provável e causa indeterminada. Timeout isolado não prova culpa do backend nem do Office Kit.
- Cada incidente gera registo persistente e exportável: ID, timestamps, versão/edição, adaptador/backend, última comunicação confirmada, testes e evidências, origem/confiança, impacto, reparações tentadas, duração e resultado.
- Nunca guardar tokens, palavras-passe, headers secretos ou payloads sensíveis nos relatórios. Logs devem ser protegidos contra alteração acidental e ter política de retenção/exportação explícita.
- Recuperação automática limitada e segura: validar configuração; redescobrir apenas fontes autorizadas; verificar endpoint/porta; reiniciar apenas o adaptador local quando seguro; renovar sessão pelos providers autorizados; reconectar; exigir snapshot completo e consistente antes de declarar recuperação.
- Não alterar credenciais, contornar autenticação, executar operações de escrita no backend nem reiniciar serviços externos sem autorização explícita.
- Falhas internas do Office Kit devem gerar relatório local para suporte e permitir auto-recuperação segura. Falhas externas devem ser atribuídas apenas com evidência suficiente.

### Social Simulation Engine e atividade real
- O escritório permanece visualmente vivo sem backend através de simulação social local pseudoaleatória, com decisões e durações variáveis, destinos, deslocações, interações e atividades como trabalhar visualmente, pausas, café, varanda, conversas e circulação.
- Repetição de atividades é permitida; não há uma rotina fixa sincronizada. Seed determinística é permitida exclusivamente para QA/reprodução de bugs.
- Simulação nunca é apresentada como trabalho real. Banner/estado persistente identifica explicitamente offline e movimento social simulado.
- Se uma ligação previamente funcional cair, a tarefa real fica interrompida/desconhecida e o incidente é registado. A simulação pode continuar sem apagar o histórico ou declarar tarefas concluídas.
- Backend detetado mas com falha confirmada coloca o agente/departamento afetado em enfermaria; backend ausente/não configurado usa estado offline, não enfermaria.
- Atividade real e progresso só podem ser mostrados a partir de dados/eventos reais e frescos do adaptador. Sem progresso fornecido pelo backend, não inventar percentagens nem barras.

### Adaptive Rendering — preservar comportamento, reduzir fidelidade
- Hardware fraco deve reduzir fidelidade/custo de renderização, não remover atividades, interações ou semântica da simulação social.
- Um único modelo de comportamento e cena alimenta vários renderers/níveis: 3D avançado, low-poly, pixel e mínimo/retro. Cada nível preserva caminhar, sentar/levantar, interagir com computador/quadro, pausas, conversas e deslocações; a representação usa menos polígonos, texturas, efeitos ou frames quando necessário.
- Separar relógio/simulação da taxa de frames do renderer: a lógica social continua a progredir mesmo com FPS baixo.
- Deteção e reavaliação de CPU, RAM disponível, GPU/VRAM/capacidades gráficas, OS, armazenamento, resolução e frame time; perfis são políticas de recursos, nunca limites de funcionalidades ou de edição.
- Ajustar qualidade, pixel ratio, sombras, iluminação, texturas, LOD, frequência de render e concorrência gráfica com histerese. Perfil manual pode sobrepor Auto. Recuperar qualidade quando houver recursos.
- Orçamentos do renderer e backend são separados para que o escritório não prejudique o backend anfitrião.

### Subsistemas de referência
- Social Simulation Engine: comportamento visual local sem autoridade operacional.
- Backend Activity Engine: snapshots/eventos reais e progresso confirmado.
- Office Health & Recovery Engine: diagnóstico, incidentes e recuperação segura.
- Adaptive Rendering Engine: renderiza a mesma simulação com níveis de fidelidade diferentes.
- Office State Manager: arbitra estados por agente/departamento e impede mistura de estados simulados/reais.

### Matriz de validação física futura
- Universal sem backend.
- Edição DGM-MAT ligada em modo read-only ao backend DGM-MAT já instalado.
- Edição VST ligada em modo read-only ao backend VST já instalado.
- Escritório standalone sem backend, responsivo, com simulação social claramente identificada.
- Testar falha de ligação depois de uma sessão live, atribuição/diagnóstico da causa, registo, recuperação, perda/retoma de snapshot, isolamento de credenciais e ausência de ações reais não autorizadas.
- PC de 2 cores/3 GB é apenas ambiente de teste; não pode definir o teto de capacidades do produto.
## Código iniciado — social simulation, health/recovery, state arbitration e resource policy (PR #55 branch, 2026-11-09)
- Implementado em código no branch ativo feat/windows-portable-host-bundle:
  - packages/scene-engine/src/social-simulation.mjs: motor social local, pseudoaleatório ponderado, duração variável, locais/atividades/interações, seed QA, clock injetado, sem tarefas/progresso de backend.
  - packages/scene-engine/src/office-health.mjs: coordenador de diagnóstico por camadas, redaction, incident store interface, tentativas de recuperação apenas locais e validação obrigatória de snapshot fresco/coerente.
  - packages/scene-engine/src/office-state-manager.mjs: arbitra offline social, sincronização, enfermaria e live; barras só com progresso backend válido e fresco.
  - packages/scene-engine/src/resource-policy.mjs: normaliza capacidades fornecidas pelo host e resolve qualidade/renderer com hysteresis, override manual, sem cortar semântica social e com orçamento do renderer separado.
- Testes correspondentes adicionados e módulos exportados pelo scene-engine; npm run check inclui validação de sintaxe.
- Limites honestos: diagnóstico ainda usa probes injetados, sem sondas reais integradas; InMemoryIncidentStore não é persistência de produção; deteção real de hardware e integração com renderer/installer continuam pendentes. Os módulos estão sujeitos ao CI do HEAD final da PR #55.
- A matriz física continua por executar: Universal offline, DGM-MAT read-only, VST read-only e standalone offline. Não instalar no PC do utilizador antes do pacote e lifecycle passarem os gates.
## Persistência de incidentes — PR #55 branch (2026-11-09)
- Novo `SqliteOfficeIncidentStore` em `packages/scene-engine/src/sqlite-office-incident-store.mjs`: histórico persistente por installationId, append/get/list/update/export, validação/corrupção, duplicados, limite de leitura e redação de campos/valores secretos.
- Windows host cria o store na base SQLite local já protegida por ACL e expõe `createDiagnostics({ probes, recoveryActions, clock })`, sempre com probes e ações locais fornecidas explicitamente pelo host.
- Teste Windows host verifica que o incidente permanece após fechar e reabrir o host.
- Ainda faltam probes reais (renderer/runtime, adapter, transporte, backend), exportação de suporte com consentimento e integração com reparação/UX. Não declarar causa sem evidência suficiente; timeouts permanecem indeterminados; não reiniciar nem escrever no backend automaticamente.
- Teste do bundle Windows: o job anterior ficou 29 minutos bloqueado depois de criar o certificado efémero, antes de qualquer comando do host. Substituídas importações PowerShell do certificado por `certutil.exe -user -addstore` explícito para Root/TrustedPublisher, com logs entre etapas. Resultado CI desta correção ainda pendente.
## Hardware detection e adaptação no Windows host — 2026-11-09
- Novo packages/windows-host/src/hardware-capabilities.mjs: recolhe OS/release, arquitetura, CPU/modelo/cores, RAM total/disponível e espaço livre. GPU/VRAM dedicada/API gráfica e resolução são providers opcionais; desconhecido permanece null e não confunde AdapterRAM com VRAM dedicada.
- Windows host calcula o perfil adaptativo no arranque, expõe factos de hardware no health e oferece refreshResourcePolicy() para reavaliação, getResourcePolicy() e setResourceOverrides() com validação antes de aplicar.
- O perfil muda fidelidade/orçamento do renderer; não remove comportamentos sociais nem corta funcionalidades. O orçamento do backend continua independente.
- Limites: falta ligar providers reais de GPU/resolução por plataforma, refrescamento periódico automático, persistência das preferências manuais e aplicação da política no renderer real.
- OfficeHealthRecoveryEngine agora impõe deadlines às probes, ações locais e verificação de snapshot; passa AbortSignal e classifica timeouts como indeterminados. Não faz restart nem writes no backend.
- O teste Windows do bundle passa a executar o launcher diretamente com cmd.exe, evitando o wrapper PowerShell adicional. A validação E2E ainda tem de terminar no HEAD final.
## Motor social ligado à preview — 2026-11-09
- A preview de browser agora usa SocialSimulationEngine real, em vez do helper antigo que escolhia atividades fixas por tick.
- Cada avatar mantém atividade, localização e eventual colega; a UI só atualiza quando o estado social muda para não reiniciar a animação a cada segundo.
- Existem cues/animacões leves para caminhar, conversar, cumprimentar, trabalhar no computador, usar quadro, café e pausa de varanda. A seleção pseudoaleatória permite repetir a mesma atividade.
- O estado sem backend fica explicitamente OFFLINE e SIMULADO. Perfil economy reduz efeitos, mas mantém a movimentação social e as mudanças de atividade.
- A preview usa seed QA fixa para screenshots reproduzíveis; runtime de produção deve usar seed variável/não fixa.
- Limite: integração atual é na browser preview; falta ligar o mesmo modelo ao renderer nativo/desktop e à arbitragem backend real. A preview não simula progresso operacional.
- Nota CI: HEAD 7d0025e falhou apenas porque o teste de preview ainda esperava o texto antigo "estado não verificado". O estado agora é explicitamente OFFLINE e SIMULADO. Teste atualizado para validar o novo texto, a utilização do SocialSimulationEngine e a preservação de animações no perfil economy; HEAD 1289644856049a05814c322676c33e76a5991981 inclui a correção.
- Precisão da deteção CPU: os.cpus() devolve processadores lógicos/threads, não núcleos físicos. O detector reporta agora cpuThreads; cpuCores fica reservado para providers que consigam medir núcleos físicos. A política usa cpuThreads como métrica conservadora quando cpuCores não existe. Esta regra foi adicionada ao contrato de hardware.
- Os snapshots de health copiam hardware e resourcePolicy em JSON antes de os devolver; consumidores não podem alterar o perfil interno através de objetos retornados.
- Diagnóstico do E2E Windows: os jobs ficavam presos na etapa de bundle depois de CNG/build. A hipótese mais provável era o processo filho herdar handles dos pipes redirecionados e impedir o drain. O teste foi alterado para redirecionar stdout/stderr do launcher para ficheiros temporários por comando, sem pipes herdados; timeout de 45s, kill da árvore e captura dos logs no erro. Ainda aguarda CI no HEAD final. O teste não deve ser considerado aprovado até o ciclo health/create/reopen/rotate/revoke/health terminar.
- Correção adicional: os providers nativos platform(), release() e arch() são invocados no default da deteção; o teste confirma que o relatório contém valores do sistema e não texto de funções.
- Correção do wrapper cmd.exe: a string /s /c termina agora com a aspa exterior adicional exigida depois da aspa que fecha o caminho do ficheiro stderr. O runner com este ajuste ainda tem de concluir o E2E.
- O teste do bundle passou a impor 20s de timeout a cada operação certutil de trust/removal, para que qualquer bloqueio do Windows Certificate Store produza falha explícita e logs em vez de deixar o runner preso.
- A assinatura Authenticode do helper também passou a correr num processo PowerShell filho com timeout de 20s, usando o certificado efémero do CurrentUser/My. O teste E2E fica assim com limites para trust, signing e comandos do host.

## Windows portable bundle CI — 2026-11-10 follow-up
- Rechecked PR #55 at exact HEAD `0e9dd8e46c9ddf3404eb9fc16b942b1e855a315b`: visual regression passed; Linux tests passed; Windows suite passed 211/214 (three expected platform skips), real Windows CNG test passed 1/1, and persistent Windows identity integration passed 2/2. Bundle construction passed. E2E failed at the first `certutil -f -user -addstore Root` operation after its 20-second deadline; no signing or host lifecycle commands ran.
- A follow-up commit adds certutil `-silent` for CurrentUser trust/removal and captures bounded native output. The effect is unverified until CI completes on the new branch HEAD. The bundle remains a test artifact, not a production installer.

## Certificate store CI correction — 2026-11-10
- PR #55 HEAD `b33425c9ef617942b120954c8c8375880f4fe9ba`: visual regression passed; Linux tests passed; Windows core, CNG and persistent identity tests passed, but the portable E2E failed before signing because `certutil -addstore` rejected the unsupported `-Silent` switch. The previous timeout diagnosis was therefore superseded for this run; no portable host operations executed.
- The .NET `X509Store` attempt also timed out at CurrentUser Root. The revised test avoids Root/TrustedPublisher mutation: production launcher must reject the untrusted ephemeral signer; a separate test-only verifier accepts only Authenticode `NotTrusted` plus exact signer thumbprint to exercise real CNG/SQLite lifecycle. Positive trusted-chain acceptance remains unvalidated until a physical Windows release test.

## Portable bundle trust boundary — revised test strategy — 2026-11-10
- The GitHub-hosted Windows runner timed out while adding a self-signed test CA to CurrentUser Root through both certutil and .NET `X509Store`. The E2E no longer attempts to modify trust stores.
- New harness signs the bundled helper with an ephemeral code-signing cert left untrusted; it asserts that the production launcher rejects it, then uses a test-only pinned-signature verifier (Authenticode `NotTrusted` + exact thumbprint) to exercise the bundled Node host, SQLite persistence and real Windows CNG create/reopen/rotate/revoke across separate processes.
- This does not prove positive trust-chain acceptance. A signed release publisher must still be validated on a physical Windows installation. Await CI on the new HEAD.

## Universal Windows bundle isolation — 2026-11-10
- `build-host-bundle.ps1` now copies only nine explicit backend-neutral scene-engine modules plus three Windows-host modules. It excludes the generic `scene-engine/src/index.mjs` (currently leaking DGM exports), DGM-MAT adapter/session files and VST files; the manifest records this allowlist and exclusions.
- The E2E script verifies the staged module set and manifest before running the host. This isolates the portable Universal Windows bundle, but does not yet fix the generic source entrypoint or the root `npm pack` edition artifacts; see issue #56.
- The latest signing attempt replaces Cert: provider access with read-only .NET CurrentUser/My lookup and explicit Microsoft.PowerShell.Security import. Await CI on the new HEAD; positive trusted-publisher acceptance remains a physical release test.
## Windows portable bundle — PowerShell syntax fix (2026-11-10)
- O E2E do runner Windows no HEAD anterior completou os 214 testes (211 pass, 0 fail, 3 skips), CNG nativo (1/1), runtime de identidade persistente (2/2) e construção do bundle; falhou antes de executar qualquer comando do host por falta de um parêntese de fecho na expressão PowerShell que valida a allowlist do manifesto.
- Corrigido em `tools/windows/test-host-bundle.ps1`: a expressão foi dividida numa variável `$manifestMismatch` e agora fecha corretamente todos os parênteses.
- HEAD com correção: `60eb648fd7fcaf381039e7805c193ac6474c87f7`. Linux CI passou; Windows E2E e regressão visual deste HEAD ainda estão em execução. Não declarar o bundle aprovado até health/create/reopen/rotate/revoke/health e validação visual concluírem no mesmo SHA.
- Para evitar desperdiçar runners em falhas de sintaxe PowerShell, o CI Windows passou a executar o parser nativo dos scripts build-host-bundle.ps1 e test-host-bundle.ps1 antes de instalar/publicar o helper .NET e executar os testes CNG. A validação E2E continua obrigatória.

## Edições isoladas — implementação inicial em PR #56 (2026-11-10)
- PR #55 foi merged em cfc16a7ec16e9b0ddf7c7ce812b3f4aa74897816 após CI Linux, Windows portable E2E e regressão visual verdes no HEAD af562d33541eedab90759c866a3062a35a1ea91b. O CI pós-merge em main também passou em Linux, Windows e regressão visual.
- Nova branch fix/edition-artifact-isolation-node-runtime trata issue #56: scene-engine/src/index.mjs deixou de reexportar DGM-MAT; novo dgmat.mjs é o entrypoint específico para DGM-MAT.
- build-edition.mjs foi refeito para staging temporário e allowlists explícitas de ficheiros por edição antes de npm pack. Universal não inclui DGM-MAT/VST; DGM-MAT inclui somente adapter/session DGM; VST não inclui código específico até existir adapter real.
- product-profile já não declara um adapter VST inexistente: adapterStatus=not_implemented e allowlist vazia. Não afirmar ligação VST funcional até implementar/testar o adapter.
- Todos os tarballs declaram Node >=22.5.0 porque o Windows host usa node:sqlite. Os workflows manuais Universal/DGM-MAT/VST foram alinhados com Node 22. A API node:sqlite continua experimental no Node 22 e essa limitação fica explícita no manifesto.
- Foram adicionados testes que descompactam/inspecionam os tarballs das três edições e verificam ausência/presença de módulos por allowlist, manifesto e runtime mínimo. CI ainda pendente neste branch.
- Limites: são source packages isolados, não instaladores OS; adapter VST, instalador, assinatura comercial e validação física continuam pendentes.

## SQLite incident concurrency — PR #60 (2026-11-10)
- SqliteOfficeIncidentStore requires transaction.immediate() and uses BEGIN IMMEDIATE for append and read/modify/write update.
- Each incident stores a monotonic revision; updates compare the old revision and atomically advance it. Caller cannot overwrite id, installationId, schemaVersion or revision.
- Legacy SQLite rows are migrated to revision 1. Corrupt/mismatched revision metadata fails closed.
- Added real node:sqlite migration test and separate-process contention test. The test proves a child update waits while a parent holds BEGIN IMMEDIATE and both updates survive with revision 3.
- Revision is not cryptographic integrity. Append-only history, keystore MAC/signature chain, chain verification, power-loss recovery and consent-based support export remain pending.

## Supervisor de ligação e ciclo de incidentes — PR #61 merged (2026-11-10)
- PR #60 was already integrated; PR #61 then added `OfficeConnectionSupervisor` and was squash-merged as `43adb778b8e03d85c1766f5f1bc68ca15ecea027`.
- Final PR #61 HEAD: `ded5a449b452fdf56048ff547279fe3b06ddda23`. Linux CI, Windows CI (including real CNG/SQLite and portable-bundle E2E), and browser visual regression all passed on that exact SHA.
- Only a previously verified live session transitioning to stale/disconnected/error opens an incident. Startup failures are not attributed as an outage.
- Supervisor observations are serialized to prevent a fast recovery racing incident persistence. Incident identity is assigned only after the store append succeeds.
- Diagnostic codes reject opaque and secret-shaped values. One outage is coalesced; recovery requires successful probes and a fresh authoritative live snapshot.
- CI lifecycle probes are injected/fake probes. Real DGM-MAT/VST adapter integration and physical-PC validation remain pending.

## DGM-MAT adapter/session hardening — branch feat/dgmat-session-hardening (2026-11-10)
- Recovered the useful source-freshness change from the divergent `feat/dgmat-runtime-state-freshness` branch without merging its 18-commit divergent history.
- DGM-MAT adapter now targets authenticated loopback `GET /runtime/state` only. Its `timestamp` is treated as the last state mutation in seconds, never as a heartbeat or snapshot-generation timestamp. Snapshot remains `synchronizing`, unsynchronized and without agent/task activity.
- One request deadline covers token acquisition, fetch and response-body parsing. Provider/fetch error text is reduced to safe allowlisted codes; 401/403 awaits bounded async invalidation.
- Each successful connection receives a fresh UUID session ID. A generation fence prevents late polls from an older connection being emitted after reconnect.
- `DgmMatLocalSessionProvider` now applies one deadline to bootstrap keystore retrieval, loopback `POST /auth/session`, and response-body parsing; caller cancellation propagates. Bootstrap credentials are not retained and access tokens remain memory-only.
- Added unit/fake tests for hanging providers, fetch/body deadlines, cancellation, secret-safe events, source mutation timestamps, reconnect identity and late-poll suppression. CI is pending on this branch.
- Após a PR #72, o bootstrap DGM-MAT já tem armazenamento CNG dedicado e composição isolada no host Windows. Restam live contract tests contra DGM-MAT ativo, validação no PC físico e backup/recuperação do perfil CNG. Nunca reutilizar a chave privada de identidade do nó como credencial de backend.
- VST has a separate read-only adapter/host preview; live endpoint compatibility and production distribution remain pending. Universal must remain free of both personal adapters and credentials.

## Validação integrada — PR #61
- Atualização: 2026-11-10. PR #61 `feat(health): supervise backend connection outages and recovery` foi integrada em `main`.
- PR final HEAD validado: `ded5a449b452fdf56048ff547279fe3b06ddda23`.
- Merge commit: `43adb778b8e03d85c1766f5f1bc68ca15ecea027`.
- CI no HEAD final: Linux e Windows concluídos com sucesso. O runner Windows publicou e exercitou o CNG host, validou persistência/isolamento, runtime de identidade e bundle portátil end-to-end.
- Regressão visual no mesmo HEAD: concluída com sucesso.
- `OfficeConnectionSupervisor` está integrado no entrypoint genérico. Só regista perda após sessão previamente confirmada como live; não confunde falha de arranque com outage. Incidentes são deduplicados e só recuperam após probes saudáveis e snapshot live fresco/autoritativo.
- Segurança: diagnóstico read-only; sem sockets/timers próprios; nenhuma escrita ou reinício remoto do backend. Códigos opacos/secret-shaped são rejeitados e o histórico diagnóstico é limitado.
- Limites mantidos: integração do supervisor no ciclo de vida do host instalado, adaptadores reais DGM-MAT/VST e validação física no PC continuam pendentes. O merge não torna o instalador comercial/produção pronto.
- Main avançou depois do merge para `2b2e0e33fbbe74e880be16330293e552a8ffa76b`; esta atualização documental parte desse HEAD.


## Host-managed connection supervision — PR em desenvolvimento (2026-11-10)
- Início da integração de `OfficeConnectionSupervisor` no host Windows: novo factory `createManagedAdapterGateway` compõe AdapterGateway, RuntimeSession, OfficeHealthRecoveryEngine, supervisor e SqliteOfficeIncidentStore da instalação.
- O host exige adapter explicitamente fornecido e probes read-only explícitos; não inicia descoberta, autenticação, rede ou comandos remotos.
- Transições emitidas pelo gateway são serializadas para o supervisor. Incidentes persistem no SQLite da instalação e a recuperação exige novo snapshot autoritativo live mais probes saudáveis.
- O host fecha gateways geridos antes de fechar SQLite. Testes usam GenericDemoAdapter apenas como integração de contrato; não provam DGM-MAT/VST real nem instalação física.

- Correção CI Windows identificada no bundle: a nova composição importava `adapter-gateway.mjs`, que transitivamente depende de `runtime-session.mjs`, `runtime-state.mjs` e `adapter-contract.mjs`; a allowlist portátil ainda não os incluía. Os quatro módulos foram adicionados à allowlist de build e à allowlist independente do teste. CI reexecutado no HEAD mais recente; integração bloqueada até Linux/Windows/visual passarem no mesmo SHA.


## Estado Git — 2026-11-11
- PR #64 foi integrada em `main` no merge commit `3ce48e9d9ae453e2d0c4cd59c429f91caef58f5a`. CI e regressão visual pós-merge foram consultados diretamente: ambos concluíram com sucesso nesse SHA.
- Nova branch `feat/host-installation-lifecycle` criada a partir desse commit.
- Incremento em curso: coordenador serializado de ciclo de vida da instalação. O contrato separa orquestração de operações específicas do SO; não afirma ainda existir MSI/MSIX, serviço Windows, assinatura de release ou driver real.
- Dados são preservados por omissão na desinstalação; remoção é opt-in explícito.


## Estado Git — 2026-11-11 (continuação)
- PR #65 integrada por squash no commit `3cba1434c9fb348de0f209f3888a53cc36c10435`; o HEAD final `95c67963d2b4c894938b2273b612dcca51e9a8a7` passou Linux, Windows e visual regression. A falha anterior foi corrigida no validador de estado `absent`.
- Nova branch `feat/sqlite-installation-lifecycle-store` parte desse merge.
- Próximo incremento: store SQLite transacional de estado de instalação, integrado na base de dados privada do host e isolado por installation ID. Não é ainda recuperação completa de instalações interrompidas nem instalador de sistema.


## PR #66 — correção do bundle portátil Windows (2026-11-11)
- O E2E do runner Windows identificou que o host importava `sqlite-installation-lifecycle-store.mjs`, ausente da allowlist de módulos copiados para o bundle.
- Corrigidas em conjunto a allowlist de build e a allowlist independente do teste E2E. O teste verifica o conteúdo real do bundle e agora exige o store SQLite.
- A falha anterior terminou em `ERR_MODULE_NOT_FOUND` durante o teste de rejeição do launcher; os testes core, CNG e identidade nativa tinham passado. A correção aguarda novo CI completo no mesmo HEAD.
- A PR permanece sem merge até Linux, Windows E2E e visual regression passarem no mesmo SHA.


## PR — checkpoints e recuperação conservadora do ciclo de vida (2026-11-11)
- A branch `feat/installation-lifecycle-crash-recovery` parte do merge #66. O coordenador passa a guardar journal de operação/fase no registo SQLite antes e depois dos passos externos críticos.
- `initialize()` apenas deteta operações pendentes e sinaliza `recoveryRequired`; não reinicia nem remove componentes automaticamente.
- `recover()` limpa instalação incompleta preservando dados e reverte upgrade interrompido quando o backup está confirmado; exige health ready antes de declarar recuperação concluída.
- Fases ambíguas (backup em curso), rollback interrompido, uninstall interrompido e transições start/stop/restart interrompidas ficam degradadas e exigem operador. Nenhuma remoção de dados é repetida automaticamente.
- Os testes usam driver/store simulados; a integração com serviço Windows/Linux e validação no PC continuam pendentes.

- O primeiro CI do novo journal detetou um fixture inválido (instalação em `absent` com versão não nula); implementação e fixture foram alinhados com `version: null` e `targetVersion` separado. A validação deve ser confirmada no HEAD atual da PR #67.


## Estado Git — integração do lifecycle no Windows host (2026-11-11)
- PR #67 foi squash-merged no commit `0d8b07d141b2e0fd0a60e902bb0f7369f50f0f35` após Linux, Windows e visual regression passarem no mesmo HEAD `96527e1b3d2bcf9d837fcc5db2cf2611f6e0f736`.
- PR #68 foi squash-merged em `864ec87c613b57837d7ac2766181678a5faf5893`. O host expõe `createInstallationLifecycleRuntime({ driver, clock })`, ligando o coordenador ao store SQLite já isolado pelo installation ID.
- Teste novo verifica install/start com driver simulado, persistência do estado e reabertura do host/base SQLite.
- Não há driver Windows real nesta alteração. O próximo passo é desenhar e testar a fronteira de inspeção/controlo de serviços e processos Windows sem inventar um serviço instalável que ainda não existe. Nenhum backend DGM-MAT/VST é alterado.


## Proteção de instalação no facade do lifecycle (2026-11-11)
- O host agora rejeita `install()` quando o `installationId` fornecido não coincide com o ID persistido do host, antes de chamar o driver ou iniciar o staging. O estado SQLite já era installation-scoped; esta verificação fecha também a fronteira de execução.
- O teste de integração cobre a rejeição sem side effects e a libertação do host reaberto em `finally`.
- Continua pendente o driver Windows real e a autorização explícita para operações de sistema.


## DGM-MAT Windows bootstrap secret — integrado em main (PR #72, 2026-11-11)

- PR #72 foi integrada por squash no commit `2395a8a841d8a0a29cc3d67a0e76eb352921f40f`; HEAD final da PR: `a616e902f8cf7fdbecbb1f5cd0a3e7a60cafc708`. CI #493 e regressão visual #413 passaram nesse mesmo HEAD.
- O job Windows validou o CNG Secret Vault nativo, persistência/isolation entre processos, segredo bootstrap DGM-MAT e bundle portátil E2E. Isto é evidência em runner Windows do GitHub, não validação no PC físico nem contra uma instância DGM-MAT ativa.
- `WindowsCngSecretVault` é uma primitiva genérica do host. A composição `createWindowsDgmMatHost` e o fluxo de bootstrap são exclusivos da edição DGM-MAT; Universal e VST não incluem essa composição nem as credenciais DGM.
- O segredo bootstrap usa namespace próprio e chave RSA não exportável no Windows Software KSP, distinta da identidade do nó. O envelope guardado em SQLite é cifrado; a capacidade reportada é OS-protected/software-backed, não TPM-backed.
- Provisionamento/remoção exigem consentimento explícito; a ligação é manual; o adaptador continua loopback GET-only/read-only e o estado operacional fica `unverified`.
- Permanecem pendentes: teste live contra DGM-MAT, validação no PC físico e recuperação/backup do perfil Windows original. Cópia SQLite isolada não recupera a chave CNG.

## Integridade autenticada do journal — PR #73 integrada (2026-11-12)

- PR #73 foi squash-merged em `e8bc303096f26b437d13b7fa820443427c72596e`; HEAD final validado: `7b390080645f910cf394ba9c10e83a2f81c8078c`. CI #502 e regressão visual #422 passaram no mesmo HEAD.
- O journal SQLite mantém a cadeia SHA-256 e acrescenta uma cadeia HMAC-SHA-256 por evento, vinculada ao domínio, installation ID, sequência, hash do evento e MAC anterior.
- No Windows, a chave aleatória de 256 bits fica no Windows CNG Software KSP, namespace `incident.journal`; o host falha fechado se a chave desaparecer depois de existirem MACs.
- A integração nativa validou persistência CNG entre processos/aberturas do host. Não prova TPM, resistência absoluta contra administrador local, anti-rollback ou recuperação após perda do perfil Windows.
- O primeiro keyed activation cria uma baseline autenticada para journals antigos; não prova que o histórico anterior nunca foi alterado.

## Keyring versionado do journal — PR #75 integrada (2026-11-12)

- PR #75 foi squash-merged em `99ecc7048ae235e89a6fa18fa62eb66f1f7a63ab`; HEAD final da PR: `2444e1f0af660cc46a12b43669a3b058c221b256`. CI #506 e regressão visual #426 passaram no mesmo HEAD.
- `configureMacKeyring()` aceita um conjunto limitado de providers com IDs únicos e uma chave ativa explícita; novas entradas usam a chave ativa e a verificação histórica seleciona a chave pelo `key_id` persistido em cada MAC.
- Os MACs históricos não são reescritos. Key IDs desconhecidos/ausentes, cadeias parciais e keyrings inválidos falham fechados. A API de provider único mantém compatibilidade.
- Este incremento é a fundação da rotação na camada de armazenamento. Ainda não implementa provisioning CNG de novas versões, comando de rotação no host, aprovação/consentimento do proprietário, retirada segura de chaves antigas, recuperação entre perfis ou âncora anti-rollback.
- A integridade autenticada protege contra alteração da base sem a chave original disponível; não representa resistência absoluta contra administrador local ou sistema operativo comprometido.

## Bloqueios globais ainda abertos

- Runtime SQLite — PR #77 em validação (2026-11-12): matriz CI proposta para Node 22 + Node 26.13.1 em Linux/Windows; regressão visual e três builds manuais de edição passam a Node 26.13.1. O package engine floor continua `>=22.5.0` até os resultados justificarem uma alteração. Node 26.13.1 é LTS e recebeu security release em 2026-11-11, mas `node:sqlite` continua Stability 1.2 — Release Candidate nos docs Node 26; Node 22 classifica-o como Experimental. A aprovação dos checks no mesmo HEAD ainda é obrigatória.
- Validar perda de energia/falha de filesystem e backup/restore em hardware físico; os testes atuais de crash são de processo/SQLite, não power-loss.
- Implementar hosts/keystores equivalentes para Linux, macOS e Android.
- Completar live E2E DGM-MAT e VST, instaladores nativos, assinatura comercial, atualização/desinstalação e licenciamento/ativação duráveis.
- Manter Universal backend-independent; DGM-MAT e VST continuam instalações isoladas, com adaptadores e credenciais apenas nas respetivas edições.



## VST read-only adapter preview — 2026-11-12

- A branch `feat/vst-readonly-adapter-2026-11-12` adds a VST-only adapter and Windows host composition. The generic `scene-engine/src/index.mjs` remains backend-neutral.
- The only VST route is authenticated loopback `GET /observer/summary` on port 8765 with `X-Token`; redirects are rejected and remote connection is disabled. Capability is limited to `read_state`.
- `createWindowsVstHost` keeps the VST control token only in memory for the active owner-approved session. `setSessionToken`/`clearSessionToken` require `ownerConsent: true`; disconnect, authentication rejection and close clear the reference. No CNG persistence is used.
- The adapter accepts fields only from an observer envelope with `ok === true`; failed envelopes suppress state/count/health values and remain synchronizing. It never copies observer-supplied agent/task arrays; both remain empty. `REAL` is informational, not authorization: `executionAuthorized=false`, `allowRiskBearingActions=false`, and `runtimeReadiness=unverified`.
- `updated_at_ms` is treated as last observer publication time, not proof of engine readiness. Missing, stale and future timestamps do not produce authoritative state.
- Each connection has a fresh UUID and generation. A bounded deadline covers token retrieval, fetch and JSON parsing. Disconnect and a newer connection attempt abort the old provider/fetch signal; late generation events are discarded.
- Unit/fake tests cover the adapter, memory-only host composition and fixed cockpit route allowlist; tarball tests inspect actual edition contents. They do not prove live VST compatibility, signed Windows host startup, or physical-PC installation.
- Universal excludes both personal adapter compositions; DGM-MAT excludes VST; VST includes only its own adapter/host files plus generic core and generic Windows vault. The VST package manifest marks the adapter `read-only-preview`, not production.
- Historical checkpoint `3aff126095e4af10d16ea65fccaeb58be983eb43` validated the then-current CNG-persisted token design. That design is retired by the current cockpit integration: the control token is now memory-only and no longer uses the VST CNG namespace.
- The documentation-only synchronization commits after that implementation checkpoint are being revalidated on the current PR HEAD before merge.
- Remaining VST gates: live read-only E2E against an actual VST instance, full signed Windows host lifecycle, trusted-publisher acceptance, and physical-PC provisioning/reconnect/disconnect/restart. Do not enable trading/write routes.

## VST cockpit integration — 2026-11-22

- PR #118 merged by squash as `c71a17728f0b2b35ac0fee5c96cc86575ce459cb`. Its exact PR HEAD `57249326152a1c75454ba80f3ac683424d4501e0` passed Linux/Windows Node 22/26 and Chromium visual regression. Post-merge workflow runs were not surfaced by the available GitHub query.
- The VST-only adapter reads twelve fixed cockpit GET endpoints plus authenticated `GET /observer/summary`; it includes learning-memory health/runtime and the bounded evidence-ledger audit summary. The unpaginated full evidence ledger is deliberately excluded.
- The VST control token is memory-only for one owner-approved session. No CNG, SQLite, config, URL, log or renderer persistence. Disconnect, 401 and close clear the reference; 403 scope denial preserves the token.
- Phase 2 is under review in PR #119 on branch `feat/vst-assistant-message-bridge-2026-11-22`: fixed `POST /assistant/message`, no arbitrary routes/methods, no automatic retries, request IDs preserved, timeout/5xx after send mapped to UNKNOWN.
- The assistant gateway is verified at VST `main` `ac88989caeff86198339de38e241b3e52560e791`. Research requires `submit_research`; read access requires `read_private_state`; exact PAPER start/pause/resume/stop phrases are blocked locally until Phase 4. 401 authentication rejection and 403 authorization denial are separate.
- VST currently has no independent `analysis` or `central_memory` conversational department. Analysis requests are explicitly tagged and routed to the existing Research queue (not a separate Analysis worker); Central Memory remains read-only and reports `NOT_CONNECTED` for conversation.
- No VST backend files, DGM-MAT implementation or Avatar Studio files were modified. Live VST E2E, Windows Authenticode policy, physical-PC validation, LAN/Tailscale and Android remain pending.

## Node runtime validation — PR #77 merged (2026-11-12)

- PR #77 merged as `d0bcd59055202e7a845bb2b103cf91c72597a1b2`; final PR HEAD `fe811f4d8b44ae81b4294bd2e108065212176bde`.
- CI run #43226023576 passed Linux and Windows on Node 22 and Node 26.13.1. The Windows jobs ran native CNG secret vault, identity, journal and portable bundle E2E checks on both Node versions; the Linux jobs ran the core suite and all three edition source-package builds.
- Visual regression #43226023574 passed after installing Chromium and rendering the responsive viewports on Node 26.13.1.
- The visual and manual edition workflows now use Node 26.13.1. The package engine floor remains `>=22.5.0`; `node:sqlite` is still Experimental on Node 22 and Stability 1.2 — Release Candidate on Node 26. Runtime compatibility checks passed, but the API maturity decision remains open.


## SQLite monotonic checkpoint journal adapter — 2026-11-12
- Branch ativa: `feat/sqlite-monotonic-journal-adapter-2026-11-12`, criada a partir de `main` HEAD `5985328ce6f1a6a2fdb766959309fbae112ac559`.
- Adicionado `SqliteMonotonicCheckpointJournal`: checkpoint finalized + prepare row persistidos em SQLite, transações `BEGIN IMMEDIATE`, validação de installation scope, geração/sequence, limite de payload, leitura após reopen e finalização idempotente.
- O adapter exige um `lockProvider.acquire/release` injetado; o teste usa lock fake em memória. Não é prova de exclusão entre processos nem está ainda ligado ao process lock do Windows host.
- Testes novos usam `node:sqlite` com ficheiro temporário, WAL e `synchronous=FULL`, reabertura da base, commit coordenado com anchor fake e reconciliação após restart.
- Limitação explícita: guarda apenas metadata de checkpoint e payload preparado. Ainda não acrescenta o evento real ao `SqliteOfficeIncidentStore`, não garante que eventHash/eventMac correspondem a um evento existente, não fornece TPM e não prova rollback/power-loss físico.
- Não declarar anti-rollback protegido. Próximos gates: ligar ao append transacional de eventos/MACs, lock cross-process real no host, fault injection com processos separados e provider TPM 2.0 com provisioning consentido.


## Monotonic checkpoint journal — PR #84 integrada e lock do host (2026-11-13)

- PR #84 foi squash-merged em `0163babd2ad2524dc1d82fe3f45e1c016070d6ee`; PR HEAD `c2598283cbe99f0d96c694f5e2f07419ce9181bd`.
- CI #554 (`43433248846`) passou nos quatro jobs Linux/Windows × Node 22/26.13.1; os jobs Windows executaram CNG nativo e bundle E2E. Regressão visual #474 (`43433249070`) passou no mesmo HEAD.
- O adapter SQLite guarda apenas checkpoint metadata e prepare payload; ainda não insere/verifica o evento/MAC correspondente no incident journal. O anchor do teste é fake e o lock de teste é em memória. Não declarar anti-rollback protegido.
- PR #85 em desenvolvimento: provider assíncrono de lock dentro do processo, partilhado pelo incident store e pelo checkpoint journal; Windows host singleton lock movido para módulo testável, com token de ownership; teste child-process para provar exclusão entre processos e teste de serialização entre writes e checkpoint.
- Limite: o singleton Windows impede outra instância oficial do Office Kit no mesmo data directory. Não é um mecanismo contra processos arbitrários que ignorem o host e abram diretamente a SQLite.
- Próximos passos: integrar append event/MAC e checkpoint prepare/finalize de forma crash-consistent, testar contention multi-process real no Windows host, implementar TPM 2.0 com provisioning consentido e validar power-loss/backup/restore em hardware físico.


## Windows host singleton lock race — 2026-11-13

PR #85 review found a TOCTOU race in stale lock reclamation: independent contenders could both observe the same dead PID and a later stale remover could delete a newly-created host lock. The branch now serializes reclamation with an exclusive sibling host.lock.recovery gate, re-reads the lock record and re-probes the PID while holding the gate, and fails closed if a gate already exists. Added coverage for stale recovery, gate contention, owner recheck and replacement-safe release. The recovery gate is intentionally not auto-stolen after a crash; operator verification is required. CI and visual regression for this new HEAD are pending, so this is not yet validated or merged.

## 2026-11-13 — Windows host lock merged; incident/checkpoint atomicity in PR #86

- PR #85 was squash-merged as `988c78f7e876f862356f657285b5938bad1ceabb`. Its final PR HEAD was `8700f3e27862387eaf0d4bb96989136d82cd9cfa`; CI run #559 (ID `43439223212`) and Chromium visual run #479 (ID `43439223186`) both completed successfully on that exact HEAD.
- The Windows host singleton lock now serializes stale-owner reclamation with an exclusive `host.lock.recovery` gate, rechecks the lock record and owner PID under the gate, and fails closed if a recovery gate is already present. A crash while holding the recovery gate requires operator verification; it is not auto-stolen. This excludes supported Office Kit host instances only, not arbitrary SQLite writers that bypass the host.
- PR #86 `feat/security: bind incident events to monotonic checkpoints` is active on branch `feat/atomic-incident-checkpoint-append-2026-11-13`. It stages an immutable incident snapshot/event/hash/MAC payload and applies snapshot, event row, HMAC row, chain head and checkpoint metadata in one SQLite finalization transaction.
- Crash recovery semantics: if the external anchor is at the prepared successor, finalize the SQLite transaction; if it remains at the predecessor, discard the uncommitted prepare; if anchor state is indeterminate, retain the prepare and fail closed.
- When the Windows host configures the incident-payload applier, the journal rejects sequence advancement without the recognized incident-append payload and rejects a prepared payload changed to `null` before finalization. A generic journal without that applier remains a metadata-only checkpoint adapter and does not anchor incident events. These guards prevent advancing checkpoint metadata while silently omitting the corresponding incident event.
- Tests use a real temporary `node:sqlite` database with WAL, `synchronous=FULL` and `BEGIN IMMEDIATE`, but the monotonic anchor is a test-only fake. This is not TPM validation.
- Explicit limitation: PR #86 does not provide a TPM provider, does not enable checkpointing by default and does not route ordinary incident `append()`/`update()` calls through an external anchor. The Windows host currently wires the synchronous prepared-payload applier into the journal; the complete production anchor lifecycle remains pending. Do not claim anti-rollback protection or production readiness.
- Universal, DGM-MAT and VST package boundaries are unchanged; this is generic core/storage work and introduces no edition-specific credentials or adapter routes.
- PR #86 was squash-merged as `edb7bd3c79051078141d54424bfcaccf249156c5`; final PR HEAD `8a98567d53e8f65ce351745047c46da18b691c11` passed CI #571 and Chromium visual #491 on that exact SHA. The first CI attempt #567 failed because a new guard also affected generic metadata-only journals; the guard was narrowed to incident-applier-enabled journals, regression tests were added, and the final HEAD passed.

## 2026-11-13 — monotonic incident writer core

The generic core now contains `MonotonicIncidentWriter`, which routes append and update mutations through `SqliteMonotonicCheckpointCoordinator.commit()`. The writer constructs payloads under the coordinator's exclusive lock and confirms the resulting checkpoint before returning the incident ID.

Prepared update payloads include the previous revision and SHA-256 digest of the exact predecessor snapshot. The SQLite journal now recognizes append and update payload kinds, requires a one-event sequence increment, and dispatches the synchronous applier inside the same finalization transaction. The Windows host callback dispatches both payload types.

At the time of this core-only increment, the writer was not yet the production host write path. The follow-up branch dated 2026-11-14 now routes public host mutations through a restricted facade and fails closed without a trusted anchor provider; its CI/visual validation is pending. The tests use SQLite/WAL with a fake monotonic anchor; they do not prove TPM, rollback resistance, power-loss durability or physical-machine behavior. A native TPM 2.0 provider and physical validation remain open. Universal, DGM-MAT and VST edition boundaries and credentials remain unchanged.


## 2026-11-14 — historical host incident write policy (superseded by PR #95 on 2026-11-15)

A follow-up branch installs `MonotonicIncidentWriter` as the only public incident mutation path on the Windows host. The returned incident facade exposes append/update plus read/verify methods, but not raw store prepare/apply methods or the low-level checkpoint journal. The Office Health recovery engine receives this same facade.

Historical state before PR #95: the default provider reported `unsupported` and all incident append/update calls failed with `monotonic_anchor_not_protected`. PR #95 superseded this blanket rule: a fresh never-protected installation may use `authenticated_only` under the strict conditions recorded in the 2026-11-15 status section. A previously protected or ambiguous installation still fails closed; startup compares a protected anchor checkpoint against the SQLite HMAC event-chain sequence and head hash.

The provider fixture is explicitly test-only. PR #91 now validates process-kill recovery at two coordinator boundaries with real SQLite/WAL, but its file-backed anchor is not TPM evidence. A native Windows TPM provider, consented provisioning, recovery after clear/reprovision, power-loss tests, backup/restore and physical-PC validation remain open. No production anti-rollback claim is made.

The host also serializes owner-consented incident MAC-key rotation with the same exclusive checkpoint lock used by append/update. A host test holds the fake anchor advance while rotation is requested, verifies rotation waits, then verifies a subsequent update is committed under the rotated key. This is protocol/host test evidence, not TPM evidence.


## Estado global confirmado — 2026-11-14 13:34 UTC

- Repositório: `AndreVazao/office-kit`; main HEAD `009766a1aac5c237dc0720294c43c6aa18141f84`.
- PR #90 `feat(windows): route incident mutations through monotonic writer` foi squash-merged em 2026-11-14. Final PR HEAD `f8771a29b9873e0e61b3701dd5931787abd52e4c`; CI run `43599933818` e visual run `43599933838` passaram no mesmo SHA. Pós-merge CI run `43600154571` e visual run `43600154514` passaram no HEAD da main.
- Não havia PRs abertas neste check-up. Permanecem duas issues abertas (#57 DGM-MAT session hardening/live validation e #58 SQLite journal/anti-rollback).
- O Windows host encaminha todas as mutações públicas de incidentes (`append`/`update`) por `MonotonicIncidentWriter`; a fachada não expõe o store bruto nem o checkpoint journal. Office Health usa a mesma fachada. Rotação da chave MAC é serializada com o lock do journal.
- Sem provider TPM confiável, o provider predefinido reporta `unsupported` e as escritas falham fechado; não existe fallback não ancorado. A leitura e a verificação de integridade continuam disponíveis.
- Os testes de âncora usam providers fake. SQLite/WAL e CNG são exercitados em CI, mas não existe provider TPM 2.0 nativo nem validação TPM/PC físico. Não declarar anti-rollback de produção.
- O bundle Windows Universal inclui os módulos genéricos do contrato/coordenador/writer; adaptadores e credenciais DGM-MAT/VST continuam fora do Universal.
- PR #91 integrou os testes de terminação real de subprocesso antes e depois do avanço da âncora; CI/visual pré-merge e pós-merge passaram nos SHAs registados acima. A âncora de ficheiro é explicitamente fake. Próximo gate: provider TPM 2.0 com provisioning consentido e compare-and-advance atómico verificável, mantendo fail-closed até validação física.
- A próxima alteração de implementação deve permanecer numa única PR pequena.


## Estado global confirmado — 2026-11-14 13:50 UTC

- Main HEAD: `419b45d4294509f1147b2d17375147cd15d1c0c9`; PR #91 squash-merged. Não existe PR aberta após a integração.
- PR #91 final HEAD `16256d4d6c01b0f652dd9694405a2d2cac23e944`; CI `43601453827` e visual `43601453873` passaram nesse SHA. CI pós-merge `43601790771` e visual `43601790788` passaram no merge commit.
- A matriz passou em Linux e Windows com Node 22 e Node 26.13.1. Os dois novos testes de terminação real de subprocesso passaram nos quatro jobs.
- O teste de crash usa SQLite/WAL real e uma âncora de ficheiro fake; não é prova de TPM, power-loss, hardware-backed ou validação física.
- PR #90 mantém a fachada única de mutação do Windows host; sem provider TPM confiável, o provider predefinido continua `unsupported` e as escritas continuam fail-closed.
- Pesquisa TBS: `Tbsip_Submit_Command` submete comandos TPM, mas Windows aplica allow-list TPM 2.0 fixa no driver desde Windows 10 1809. `TBS_SUCCESS` não garante sucesso no TPM; o código de resposta TPM tem de ser interpretado. NV counter é de oito octetos e increment-only; não assumir que CNG Platform Crypto Provider oferece contador monotónico.
- Não executar `TPM2_NV_Increment` como probe nem provisionar índice sem consentimento. Nenhuma operação TPM foi executada nesta execução.
- Próximo gate: provider Windows TPM 2.0 com contrato suportado, consentimento, identidade de índice persistente, deteção de clear/reprovision e compare-and-advance verificável; depois power-loss, backup/restore e hardware físico. Manter fail-closed.


## 2026-11-14 — monotonic writer host-process contention
- Current main after PR #92: `05fe4f0bb1b67e02a058e3ef98fdb7d74aca5250`; post-merge Office Kit CI run `43602478137` and Chromium visual run `43602478136` both passed on that SHA.
- PR #90 routes all public Windows host incident append/update operations through `MonotonicIncidentWriter`; PR #91 covers process termination before/after anchor advancement using real SQLite/WAL and a test-only fake anchor; PR #92 records the TPM/TBS implementation limits.
- New work branch `test/monotonic-writer-host-contention-2026-11-14` adds a process-level integration test: one process holds the host singleton lock and commits through the monotonic writer; a second process must be denied before entering the writer boundary; the parent then reopens SQLite and checks event/checkpoint consistency.
- This test uses real SQLite/WAL and the real process lock implementation, but an in-memory fake monotonic anchor. PR #93 test HEAD `782b587b4e26898400b44473dd53b64423416066` passed CI run `43603350677` across Linux/Windows Node 22 and Node 26.13.1 (the new test passed in all four jobs); Chromium visual run `43603350684` passed on the same SHA. It does not validate TPM, power-loss, direct external SQLite writers or a physical PC.
- Keep protected/ambiguous incident writes fail-closed until a trusted Windows TPM 2.0 provider is implemented and physically validated. PR #95 allows authenticated-only writes only for a fresh never-protected installation; this does not provide rollback protection. Do not infer hardware protection from fake test capabilities.


## 2026-11-14 — DGM-MAT session clock guard
- PR #94 adds finite Date-range clock validation before token reuse/bootstrap and before storing the session expiry; `getState()` validates the clock even when the token cache is empty.
- New tests cover invalid clocks before bootstrap and a clock that becomes invalid after the local session response. The first CI attempt on HEAD `1099dc9e2b5eb144a093f4f4bb6226087a77431a` exposed a short-circuit in `getState()`; the code was corrected on `738cb1a128da855ef875d6a6f741006d98af9bdc`.
- Final documentation-synchronized PR #94 HEAD `9cea25e098bcd5c1467b05abc21c93921f23d1bc` passed CI #604 (`43604372228`) on Linux/Windows Node 22 and Node 26.13.1, with both new tests passing in all four matrix jobs; visual #524 (`43604372222`) passed on the same SHA.
- No endpoint, scope, permission or credential lifetime was expanded. DGM-MAT remains loopback-only, GET-only/read-only for runtime inspection; live instance and physical-PC validation remain open.


## Estado global confirmado — 2026-11-15 (PR #95 integrada)

- Main HEAD: `68be0150c8f5ecd5a59f28a99426110c0c9fed08`, squash merge da PR #95.
- PR #95 final HEAD: `514736e844a51da0d3b3e74f0485e6b535d14eb1`.
- CI #43710997821 e Chromium visual regression #43710997810 concluíram com sucesso no mesmo PR HEAD. A matriz CI passou em Linux/Windows com Node 22 e Node 26.13.1; os passos nativos Windows CNG, identidade, DGM/VST vaults, journal CNG e bundle E2E passaram nos jobs Windows.
- O novo teste específico `authenticated_only` usa SQLite real em ficheiro temporário, mas um secret-vault fake de teste e o provider de âncora `unsupported`. Não é teste TPM nem prova de CNG físico para esse cenário. O workflow contém também testes CNG nativos separados.
- Em instalações novas nunca protegidas, `authenticated_only` permite append/update quando o provider declara explicitamente `unsupported`, não existe prepare pendente, a geração local é zero e a cadeia SHA-256 + HMAC é verificada. O estado declara `rollbackProtection=unsupported` e `hardwareBacked=false`.
- O CNG vault mantém um marcador de enrollment depois de uma instalação entrar em `protected`. Se a âncora desaparecer numa instalação marcada, o host passa a `recovery_required` e bloqueia escritas; não existe downgrade silencioso.
- HMAC deteta adulteração da base enquanto a chave original está disponível; não deteta por si só rollback/truncagem para um backup antigo internamente válido. Não declarar anti-rollback de produção.
- PR #94 integrou validação do relógio da sessão local DGM-MAT. Main commit `a72d966239dc1e60ac98e4a5cf1214bc8ea145db`; final PR HEAD `9cea25e098bcd5c1467b05abc21c93921f23d1bc`; CI `43604372228` e visual `43604372222` passaram no mesmo SHA. Continua sem live E2E contra uma instância DGM-MAT.
- Estado auditado após PR #95: zero PRs abertas, issues #57 e #58 abertas, 55 branches listadas. A separação Universal/DGM-MAT/VST mantém-se.
- Bloqueios principais: provider Windows TPM 2.0 real e consentido; testes físicos de clear/power-loss/backup-restore; providers Linux/macOS/Android; live E2E DGM-MAT/VST; hosts/instaladores comerciais, assinatura, licenciamento e recuperação multiplataforma.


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
 - Initial final-HEAD validation completed on `f5dd92a71a148b5cc10a0c296f52072c4e075c71`: CI run `43886278807` and Chromium visual regression run `43886278917` both passed on that exact SHA on 2026-11-16. The follow-up documentation-only commit must be revalidated independently; these earlier results are not treated as checks for a later SHA. Before merge, both required workflows must report success for the exact current PR head; green results from `f5dd92a71a148b5cc10a0c296f52072c4e075c71` do not authorize merging a later commit.
## 2026-11-17 — Windows TPM capability probe

- Main HEAD after PR #102: `5319c132386a6d619cafa13e0bf2669103623ce8`.
- PR #101 was squash-merged as `e7388306caadb24861501504af587f6b382712cb`; it adds real SQLite/WAL backup rollback and prefix-truncation regressions, while the anchor/host factories remain test fakes.
- PR #102 was squash-merged as `5319c132386a6d619cafa13e0bf2669103623ce8` from final PR HEAD `707ad1c2f07347f3379df1293b9e82cc1b93642d`; CI `44041193372` and visual `44041192318` passed on that exact SHA.
- PR #102 adds a read-only TBS `TPM2_GetCapability(TPM_CAP_COMMANDS)` probe. It does not provision NV, prove TBS command permission, expose an anchor, or promote protection.
- The Windows native integration test accepts unavailable/no-TPM outcomes, so CI success is not proof that a physical TPM answered.
- PR #103 hardened TPM response framing and added a deterministic .NET protocol harness. It was squash-merged as `51d5db49309e02f2e42594194ab778651e26d2ae` from final PR HEAD `dd6e74faf7d66b3f6459a397f3357b2bf759e5eb`; CI `44095809628` and visual `44095809554` passed on the same SHA. The harness uses synthetic response frames, not a physical TPM.

- Issue #104 opened 2026-11-17 to track isolated native hosts and production installers for Universal, DGM-MAT and VST. The source package builder has three edition allowlists, but the current Windows portable bundle script is Universal-only; DGM-MAT/VST installable desktop artifacts remain absent.

- Post-merge main SHA `51d5db49309e02f2e42594194ab778651e26d2ae` passed CI `44096288229` and visual `44096287944` on the exact same SHA. Windows jobs passed the TPM parser harness, native CNG checks and portable Universal bundle E2E; no physical TPM or PC installation was validated.


### 2026-11-17 — Edition-specific Windows CLI entrypoints

The current packaging gap is tracked by issue #104. The next implementation slice adds isolated DGM-MAT and VST CLI entrypoints to their respective source packages, preserving the existing Universal data root. Both start disconnected and expose an explicit JSON-lines control loop for health, credential-presence status, connect, read-only snapshot, disconnect and shutdown. Credential values are rejected from arguments/control messages and never emitted. The source packages remain distinct; no edition-specific Windows portable bundles or commercial installers are delivered by this slice.


## 2026-11-17 — Windows edition CLI and portable bundle work

- PR #106 integrated separate DGM-MAT and VST Windows CLI entrypoints. Final PR HEAD `14c9e8d9e3863042fa1eba51db7133433df359ba` passed CI #44102217430 and visual #44102217301 on the same SHA; merge commit `43f59f4f200041877c2cee6bbb7eb96096ce9fb8` passed push CI #44102956139 and visual #44102956070.
- The CLI entrypoints start disconnected, accept only explicit health/credential-status/connect/snapshot/disconnect/shutdown commands, reject credentials in argv/control messages, and retain separate DGM-MAT/VST data roots. The adapters remain read-only.
- Branch `feat/windows-edition-portable-bundles-2026-11-17` adds DGM-MAT/VST portable bundle construction from `getEditionFileAllowlist()`, exact artifact-content checks, a temporary CI-only trusted publisher for CNG helper smoke tests, launcher startup checks and JSON-lines command-loop tests.
- The branch is pending CI/visual validation. Its output is a portable runtime bundle, not a commercial installer. No live backend or physical-PC installation is claimed.
- Issue #104 remains open for MSI/MSIX, lifecycle, publisher signing, native Linux/macOS/Android hosts, artifact distribution and per-edition installation/uninstallation validation.


## 2026-11-21 — Current Office Kit checkpoint

- Main HEAD: `e4800a76747f84b35e0f14fa4babf071c2d30de2`.
- PR #107 was squash-merged as `b27136a974d25bb1f3572a5bdb8700f359ac2627` from final PR HEAD `75fd8d027d69d49fc11c0b20f7e1d58d5eece0e4`. It adds portable Windows bundles for Universal, DGM-MAT and VST. CI [44911614409](https://github.com/AndreVazao/office-kit/actions/runs/44911614409) and visual regression [44911614342](https://github.com/AndreVazao/office-kit/actions/runs/44911614342) passed on the same final PR HEAD.
- Portable bundles are not MSI/MSIX installers or commercial signed releases. No live backend or physical-PC installation is claimed.
- Issue #110 remains open: the bounded Get-AuthenticodeSignature baseline still uses a process-environment SHA-1 thumbprint. Installer-authenticated publisher policy, SHA-256 SPKI pinning, exact signature/signer binding and explicit install/update/offline-startup revocation behavior remain production gates.
- PR #111 added a third real child-process crash boundary inside SQLite incident finalization. It was squash-merged as `b8cff02dd9f74886df6c39895213cc03e31a4bbf` from final PR HEAD `362ac780cb7f9c31b7111ac6b7384a2179357abb`. CI [44912644014](https://github.com/AndreVazao/office-kit/actions/runs/44912644014) and visual [44912644019](https://github.com/AndreVazao/office-kit/actions/runs/44912644019) passed on that exact PR HEAD; the new test was observed passing in all four CI matrix jobs. Post-merge CI [44913217716](https://github.com/AndreVazao/office-kit/actions/runs/44913217716) and visual [44913217681](https://github.com/AndreVazao/office-kit/actions/runs/44913217681) passed on main.
- Evidence boundary: SQLite/WAL and child-process termination are real in CI; the monotonic anchor is a file-backed test fake. This does not prove TPM, hardware rollback resistance, power-loss durability or physical-PC behavior.
- PR #108 is a separate Avatar Studio draft under `avatar-studio/`; this Office Kit runtime pass did not modify it.
- Open production gates: #110 Authenticode; #104 installers/native hosts; #109 licensing/activation; #58 TPM and physical recovery; #57 live DGM-MAT session validation.


## 2026-11-21 — lifecycle store installation identity binding

PR #113 was squash-merged as `e4800a76747f84b35e0f14fa4babf071c2d30de2` from final PR HEAD `6c2295d569ed8b64170dcd3dcb641987b0399445`. On the exact PR HEAD, CI [44914347607](https://github.com/AndreVazao/office-kit/actions/runs/44914347607) passed Linux and Windows on Node 22 and Node 26.13.1; the two new partition-binding regressions were observed passing in all four job logs. Visual regression [44914336936](https://github.com/AndreVazao/office-kit/actions/runs/44914336936) passed on that same HEAD. Post-merge main CI [44914574477](https://github.com/AndreVazao/office-kit/actions/runs/44914574477) passed all four jobs and visual regression [44914574487](https://github.com/AndreVazao/office-kit/actions/runs/44914574487) passed on the merge commit.

The store now rejects a record whose `installationId` differs from its SQLite partition on both save and load. This prevents a mismatched persisted JSON record from making the lifecycle controller pass another installation ID to the injected driver. The new store regression uses a real `node:sqlite` connection with an in-memory test database. The separate host-composition test persists through the host's real SQLite file across close/reopen, but its OS/package driver remains injected/fake. This is a partition-consistency fix, not authenticated-record tamper protection, an MSI/MSIX installer, a native Windows service driver or physical-PC validation.


## 2026-11-21 — SQLite license-seat concurrency evidence

- PR #115 adds a real multi-process activation race test using two independent Node.js processes and one local SQLite/WAL database.
- A parent connection holds `BEGIN IMMEDIATE` until both processes reach the registry transaction boundary. With a test entitlement limited to one installation, exactly one process activates and the other receives `installation_limit_reached`; a fresh connection confirms one active installation.
- Final tested PR HEAD: `0b4bbcf12716ef856f1c66e89ebdd9a07de5f590`. CI [44916584036](https://github.com/AndreVazao/office-kit/actions/runs/44916584036) passed all Linux/Windows Node 22/26.13.1 jobs; visual regression [44916584062](https://github.com/AndreVazao/office-kit/actions/runs/44916584062) passed on the same SHA.
- The verifier is a deterministic test fake. This proves same-host multi-process seat serialization only; it does not prove production signature trust, cross-PC/offline enforcement, power-loss durability, or physical-machine behavior.
- Remaining licensing gates: host integration, trusted release keyring and rotation, durable platform identity, backup/recovery, activation UX, and security review.

## 2026-11-22 — Authenticode environment pin removed from production path

The follow-up branch `fix/windows-publisher-env-pin-fail-closed-2026-11-22` removes the implicit process-environment thumbprint from `verifyAuthenticodeHelper` and removes the environment-variable prerequisite from the DGM-MAT/VST portable launcher. The default production host has no authenticated publisher-policy provider yet, so it fails closed with `windows_host_publisher_policy_unavailable` before opening SQLite. The explicit thumbprint argument remains only for isolated verifier tests; separate test runners may still use the environment variable for their injected signature-integrity verifier. This is not an Authenticode production solution: installer-provisioned SHA-256 SPKI policy, exact signature binding, revocation policy and native Windows positive/negative tests remain open under issue #110. Do not distribute the Windows host until those gates pass.


## 2026-11-23 — Main checkpoint after PRs #131, #132 and #133

Main HEAD: `d97522e5f3797ee232e5fde74185805eb5a13aea`.

- PR #131 — documentation synchronization — was squash-merged as `c9367bbd7ef9a9b7e677d299ddf5cfa080e76a15`. Its CI and visual checks passed on final PR HEAD `ffdb15824298c10822d36fa6d068d6e1671bc723`; no independent post-merge run was reported for that documentation merge.
- PR #132 — VST public health/private authentication boundary — was squash-merged as `2dcfcb6d892ebdcf454855d736a3dc086df31869` from final PR HEAD `793c11fbd5ad8cf7992aff855ae40b62ab20a869`. CI run [45207975655](https://github.com/AndreVazao/office-kit/actions/runs/45207975655) passed Linux/Windows Node 22/26.13.1 and visual regression [45207975761](https://github.com/AndreVazao/office-kit/actions/runs/45207975761) passed on that exact HEAD. Issue #129 closed automatically.
- PR #133 — nullable Windows CNG `AlgorithmGroup` handling — was squash-merged as `d97522e5f3797ee232e5fde74185805eb5a13aea` from final PR HEAD `33a749b3542d5c28d96adb3fadba09b3b6480a9b`. CI run [45211264089](https://github.com/AndreVazao/office-kit/actions/runs/45211264089) passed all four Linux/Windows Node 22/26.13.1 jobs, including CNG host publish, protocol tests, real Windows CNG persistence/isolation, DGM-MAT secret vault, VST memory-only token lifecycle, incident journal, node identity and Universal/DGM-MAT/VST portable bundle E2E. Visual regression [45211264197](https://github.com/AndreVazao/office-kit/actions/runs/45211264197) passed on that exact HEAD. Issue #130 closed automatically.
- CNG nullability fix extracts a fail-closed group comparison helper. Null and non-RSA groups are rejected. Existing exportability, RSA key-size, namespace and installation-scoping checks remain unchanged. No nullable suppression was added. Both Windows build logs contain no CS8602 warnings.
- The GitHub main branch was compared with merge commit `d97522e5f3797ee232e5fde74185805eb5a13aea` and found identical. Pre-merge validation is confirmed on each exact PR HEAD; no post-merge workflow run was returned for #132/#133 at the time of this checkpoint.
- No VST or DGM-MAT backend repository was changed. Avatar Studio (#108) was not modified. No PAPER controls or remote VST transport were enabled. No physical-PC or live backend E2E is claimed.

Open production/security gates include #110 Authenticode publisher policy and revocation; #104 native installers and lifecycle; #109 production licensing/activation; #58 real TPM/anti-rollback and physical recovery; #57 live DGM-MAT; #121 backend-enforced PAPER controls; and #124 private VST remote transport.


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


## 2026-11-25 — exact-head validation refresh

- Main remains `027851c04ff1b23d239b90a06bfc4ef84aecf425`; push CI [45221372710](https://github.com/AndreVazao/office-kit/actions/runs/45221372710) and visual regression [45221372578](https://github.com/AndreVazao/office-kit/actions/runs/45221372578) both passed on that exact main SHA.
- PR #139's documentation checkpoint HEAD `c64e45522b71cc5cc6bbcaa3d8dc4e270afa7899` passed CI [45624054630](https://github.com/AndreVazao/office-kit/actions/runs/45624054630) in all four Linux/Windows Node 22/26.13.1 jobs and visual regression [45624032952](https://github.com/AndreVazao/office-kit/actions/runs/45624032952) on the same SHA.
- PR #108 HEAD `0bae4e7b7095863efe04d5b76f480cdcf69603d2` passed CI [45564991138](https://github.com/AndreVazao/office-kit/actions/runs/45564991138) in all four matrix jobs and visual regression [45564991305](https://github.com/AndreVazao/office-kit/actions/runs/45564991305). The branch is 214 commits ahead and 24 behind current main; all changed files remain under `avatar-studio/`. Keep Draft, reconcile with main before merge, and complete the real-browser/GLB acceptance gates.
- This entry is a historical exact-SHA record. The documentation-only commit that adds it creates a new PR #139 head and requires fresh CI and visual regression; the green results above must not be carried forward to that new SHA.

PR #139 remains Draft. Issues #104, #110, #140 and #141 and physical-PC acceptance remain open. The host stays fail-closed; no installer format has been selected and no TPM-backed anti-replay provider is claimed.


## 2026-11-27 — unsigned MSIX structural prototype and CI correction

PR #139 added an isolated MSIX packaging experiment under tools/windows/msix-prototype/. On the code checkpoint 2ead8f6a544303e5525bacbe37db5c4a23c38bf5, CI [#46008048821](https://github.com/AndreVazao/office-kit/actions/runs/46008048821) passed all four Ubuntu/Windows Node 22/26.13.1 jobs and visual regression [#46008048810](https://github.com/AndreVazao/office-kit/actions/runs/46008048810) passed on the same SHA. Both Windows jobs built the .NET probe, ran the forged-SystemRoot/WINDIR check, built and unpacked the unsigned MSIX, inspected the manifest/block map/executable, and completed the existing CNG/WinTrust and three portable edition bundle tests.

The MSIX output is deliberately unsigned and uses a development-only publisher. The bootstrapper executable is still a diagnostic probe: it reports GetSystemDirectoryW and package identity, then exits. It does not launch Node, authenticate a parent/child handoff, install/activate the package, demonstrate runtime PICE tamper blocking, or implement upgrade/rollback/repair/uninstall. Issues #104, #110, #140 and #141 remain open. No installer or production readiness is claimed.

The preceding exact head 868769e291613ac12c02c724779943ae11c946e8 had a real test failure: windows-service-inspection.test.mjs still expected 60 seconds to be rejected after the implementation raised its maximum to 90 seconds to accommodate the 60-second CIM operation timeout plus process overhead. The test was corrected on 2ead8f6 to reject values below 250 ms and above 90 seconds, and to accept/assert the 90-second upper boundary. No failing test was skipped or suppressed.

The MSIX prototype build is being hardened to refuse filesystem roots, the repository root, output paths containing the repository, reparse-point output directories and non-empty output directories. It no longer recursively deletes a caller-supplied output path. New Windows CI tests verify that a sentinel file in a non-empty output directory remains unchanged. This additional guard is awaiting validation on the next exact PR head.

## 2026-11-28 — signed MSIX activation experiment

- Extended the isolated .NET bootstrap probe to report both package full name and package family name. When running with package identity, it writes a uniquely named diagnostic marker under that package's LocalState directory. The marker is evidence of execution with the installed package identity, not a production IPC credential.
- Added tools/windows/msix-prototype/test-package-activation.ps1. Each Windows CI job creates a short-lived self-signed code-signing certificate, imports only its public certificate into the runner's Local Machine Trusted People store, signs the experimental MSIX, installs it with Add-AppxPackage, activates the app through the Windows Shell AppsFolder identity, verifies package identity and the GetSystemDirectoryW result, verifies that the installed manifest declares Package Integrity Enforcement, uninstalls the package and removes the temporary trust entry.
- CI checkpoint dc8c202e89db51be93fe51b319bcd60c6d92bbc8 passed Office Kit CI run 46150519236 on all four Ubuntu/Windows Node 22/26.13.1 jobs. The signed install/activation step passed on both Windows Node versions. Visual regression run 46150519209 passed on the same checkpoint.
- Subsequent README formatting commit 7588a8e5d086084a4c845ef2ce3bec1cfa7fd7ba and this canonical documentation synchronization are later commits. The dc8c202 checks are historical for those later SHAs; exact-head CI and visual validation must be re-run and reported independently.
- Evidence boundary: the certificate is ephemeral and self-signed, and the test runs on GitHub-hosted Windows runners. It does not establish commercial publisher trust, runtime PICE tamper blocking, production Node launch, authenticated parent/child IPC, CNG publisher-policy provisioning, upgrade/rollback/repair, full retained-data cleanup or physical-PC acceptance. Universal, DGM-MAT and VST are not production-ready from this experiment.


## Exact-head evidence refresh — 2026-11-29

Code/test evidence checkpoint (before this documentation-only refresh): `99535de77c77356bcb1b92c54bc90ea2b67b079a`. The six documentation updates below are later commits and require fresh exact-head CI and visual validation.

- Office Kit CI [#46156068893](https://github.com/AndreVazao/office-kit/actions/runs/46156068893): all four Ubuntu/Windows Node 22/26.13.1 matrix jobs passed. Both Windows jobs passed the MSIX output-directory safety checks, unsigned package build/unpack, ephemeral-certificate package signing/install/Shell activation, installed PICE process-trust-label inspection, write-handle denial check, native WinTrust/CNG tests and the Universal/DGM-MAT/VST portable bundle E2E tests.
- Visual regression [#46156068879](https://github.com/AndreVazao/office-kit/actions/runs/46156068879): passed on the same exact HEAD.
- The installed-package test reports `processTrustLabelAceVerified=true` and `packageExecutableWriteAccessDenied=true`. It deliberately reports `runtimeTamperBlockingVerified=false`: no offline/privileged package modification or Windows repair/remediation was simulated.
- The MSIX entry point remains a diagnostic probe. It does not launch Node, authenticate a host process, or establish parent/child IPC. The production SystemRoot resolver still consumes inherited SystemRoot/WINDIR; a matching forged pair can still select a decoy root. Issue #140 remains open.
- No protected monotonic publisher-policy high-water mark exists; the default anchor remains unsupported/fail-closed. Issue #141 remains open.

These checks apply only to this exact GitHub-hosted CI HEAD. They do not establish commercial publisher trust, physical-PC acceptance, production installer/update/repair/uninstall, runtime PICE tamper remediation, authenticated host handoff, or anti-replay. Keep PR #139 Draft and do not merge on this evidence alone.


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

## 2026-11-29 — real MSIX activation test failure and correction

The documentation-updated checkpoint `15a6864f241140f5e0fbde6e73438b6af30ddc79` exposed a real Windows Node 26.13.1 failure in the signed MSIX activation integration step. CI [#46269700260](https://github.com/AndreVazao/office-kit/actions/runs/46269700260) failed only in the Windows Node 26.13.1 job; Ubuntu Node 22/26 and Windows Node 22 passed. Visual regression [#46269700240](https://github.com/AndreVazao/office-kit/actions/runs/46269700240) passed on the same failing code/documentation HEAD.

The failing PowerShell assertion reported that the activation marker object had no `ok` property. The test did not treat the marker as valid and the workflow remained red. The correction on code checkpoint `5acd9586d0329d030edf5c100f7d0795f1f5ef39` serializes the diagnostic result once while its compile-time anonymous type is available, writes that exact UTF-8 JSON string to both stdout and the package LocalState marker, and validates that the marker is a non-empty JSON object with the required `ok` and `probeOnly` fields before reading it. This preserves the integration assertion; it does not skip, fake or weaken it.

Fresh CI and visual regression are required on the documentation-updated head created after this correction. The runs associated with `5acd958` are separate from the earlier failed run and must not be conflated. The MSIX experiment remains test-only: ephemeral self-signed publisher, hosted Windows runners, no Node launch, no authenticated IPC, no commercial trust, no privileged/runtime tamper-remediation proof and no physical-PC acceptance. Issues #104, #110, #140 and #141 remain open. PR #139 stays Draft.


## 2026-11-29 — authenticated bootstrap handoff design decision

Added `native/windows/OfficeKit.Bootstrapper/HANDOFF_PROTOCOL.md` as the security contract for the next Windows bootstrap milestone. Do not treat a named-pipe name, PID, command line, environment variable, same-user ACL or self-reported JSON as peer authentication. A private inherited anonymous pipe is only a transport candidate; the host must independently establish the actual creating process, stable process handle, executable image and package family identity through a reviewed Windows API path. Do not send a MAC key over an unauthenticated channel and call it authenticated.

After OS peer verification, the first message is a one-shot UTF-8 JSON frame with a 4-byte little-endian length, 16 KiB maximum, strict version/operation allowlist, random session nonce, sequence zero, installation ID and one explicit edition. No arbitrary arguments or environment overrides are permitted. All failed checks must stop startup before SQLite, CNG publisher policy, credentials or adapters are opened.

This is design/documentation only. The MSIX executable remains a diagnostic probe; no Node process is launched and no IPC implementation exists. Issue #140 remains open, alongside independent installer (#104), Authenticode (#110) and anti-replay (#141) gates. The PR must remain Draft until implementation, adversarial CI and physical acceptance are complete.


## 2026-11-29 — Windows process identity API research

Added `native/windows/OfficeKit.Bootstrapper/PROCESS_IDENTITY_API_RESEARCH.md` to document the Windows API primitives available for process image/package identity, process-handle lifetime and explicit handle inheritance. The key distinction is preserved: querying a process through a stable handle binds data to that process object, but does not alone authenticate the process that created the child. PID-only, parent-process-attribute, inherited-pipe and same-user-ACL claims remain insufficient.

No production code path changed. The probe remains diagnostic-only, does not launch Node, and does not implement IPC. Issue #140 remains open pending an isolated adversarial harness and a complete creator-authentication proof.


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

## 2026-12-12 — PR #139 exact-head evidence

PR #139 was rechecked at `0d2240391836193bc90467e6deccdc6b900d0c4e`. Exact-head CI run [48840649162](https://github.com/AndreVazao/office-kit/actions/runs/48840649162) passed all four Ubuntu/Windows Node 22/26.13.1 jobs; visual run [48840649067](https://github.com/AndreVazao/office-kit/actions/runs/48840649067) passed. Windows jobs executed the System32 API probe, strict handoff frame checks and process-identity lab. These tests do not establish an authenticated production launcher/IPC channel: the bootstrapper remains probe-only and does not launch Node. The production resolver still trusts inherited SystemRoot/WINDIR. Anti-replay lacks a protected monotonic anchor; installer provisioning, complete native certificate/revocation coverage and physical acceptance remain open (#104, #110, #140, #141). Governance issue #142 remains open and no administrative settings were changed. PR #139 stays Draft. This conversation's Office Kit work remains scoped to #139; Avatar Studio/#108 is handled separately. No backend repositories, main branch or external infrastructure were changed.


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
