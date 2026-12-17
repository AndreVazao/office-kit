# Office Kit — arquitetura canónica

Este documento define as fronteiras técnicas. É intencionalmente agnóstico quanto ao framework final até que um protótipo seja medido em dispositivos reais.

## Current product and Windows trust checkpoint — 2026-12-02

- Universal remains backend-neutral and shares only the generic core. DGM-MAT and VST retain separate adapter/session composition, credentials boundaries and installation data roots.
- PR #139 code/test HEAD `273ff9ce6f3217d6a52d013d048c840794e6b9b7` passed CI [#46891156096](https://github.com/AndreVazao/office-kit/actions/runs/46891156096) and visual [#46891156330](https://github.com/AndreVazao/office-kit/actions/runs/46891156330) on the same SHA.
- The isolated process lab passed parent-attribute spoof, duplicated-handle identity and substituted-handle demonstrations in both Windows Node jobs. It does not authenticate a creator or IPC peer.
- The strict parser passed 17 format cases. It explicitly reports replay protection is not implemented; its nonce is format-only and identical frames can be decoded repeatedly.
- MSIX activation still uses an ephemeral self-signed certificate on hosted Windows runners. Package Trust Label/write-denial checks do not prove runtime PICE tamper remediation or commercial publisher trust.
- The bootstrapper remains probe-only; no Node launch or IPC is wired. The production SystemRoot resolver remains environment-derived (#140), and the default monotonic anchor is unsupported (#141). No installer lifecycle or physical-PC acceptance is claimed.
- PR #108 exact HEAD `37ec1fba32b6be879b448c9c511591947339549c` passed CI #46815237512 and visual #46815237554; manual browser/GLB acceptance remains pending.
- PR #139 remains Draft; no merge or production-readiness claim.

## Historical product and Windows trust checkpoint — 2026-12-01

- **Universal:** remains a backend-neutral edition. It must not import DGM-MAT/VST adapters, session providers or credentials.
- **DGM-MAT:** retains its own adapter, consented local session/bootstrap and CNG secret-vault composition. Live backend and physical recovery acceptance remain open (#57).
- **VST:** retains its own read-only adapter and memory-only session token boundary. Remote Tailscale transport remains disabled (#124); PAPER controls remain disabled until the backend enforces the condition atomically (#121).
- **Windows package experiment:** PR #139 HEAD `d161d80273787470d3e7a108e90e3325398745fb` passed CI #46456959661 and visual #46456959708. Both Windows jobs signed the prototype with an ephemeral self-signed certificate, installed and activated it through Windows Shell, checked package identity and the OS-derived system directory, inspected the PICE declaration/trust-label ACL and verified ordinary-process write denial.
- These tests do not prove commercial publisher trust, runtime PICE hash-tamper remediation, authenticated Node handoff, anti-replay, production update/rollback/repair/uninstall, or physical-device acceptance. The probe does not launch Node. The production resolver still trusts inherited SystemRoot/WINDIR; issue #140 remains open.

## 1. Regra de independência

O backend anfitrião é o sistema autoritativo e corre no seu próprio ciclo de vida. O Office Kit é um consumidor de eventos/estados e um emissor opcional de comandos explicitamente autorizados. O backend deve funcionar se o Office Kit nunca for instalado.

**Direção de dependências:**

```
Backend do projeto ──> contrato/adaptador ──> modelo de estado visual ──> cena/renderizador
                                            ↑
Configuração do escritório ──> modelo de cena ┘
Editor visual ──> configuração validada ──> modelo de cena
Simulação social local ──> animações ambientais (sem autoridade operacional)
```

O renderer não importa módulos internos de VST ou de qualquer projeto. Um adaptador traduz o protocolo do projeto anfitrião para o contrato público do Office Kit.

## 2. Camadas

### A. Contratos e modelo de domínio
Tipos versionados e neutros para projetos: Office, Building, Floor, Department, Room, Agent, Avatar, Furniture, Waypoint, Theme, ViewPreset, BackendConnection, AgentStatus, TaskSummary, DiagnosticEvent e Capability.

O modelo de domínio não deve depender de Three.js, DOM, Android, Electron/Tauri ou de uma API de backend específica.

### B. Configuração
Formato declarativo versionado (JSON como primeira opção), com schema e migrações explícitas. Guarda composição, nomes, posições, avatares, mobília, temas, opções sociais e preferências de visualização. Não guarda segredos nem tokens de autenticação.

A configuração é validada antes de entrar na cena. Configurações desconhecidas/incompatíveis devem produzir erros compreensíveis e nunca substituir silenciosamente o último ficheiro válido.

### C. Adaptadores de backend
Cada integração implementa um contrato comum de ligação, eventos, snapshot, heartbeat/idade do estado, capacidades e comandos opcionais. O adaptador:
- identifica o projeto e a instância a que está ligado;
- traduz estados de agentes/tarefas para tipos neutros;
- expõe quando o estado é atual, atrasado ou desconhecido;
- declara explicitamente quais as capacidades de comando disponíveis;
- trata autenticação e permissões no sistema anfitrião, sem expor segredos à cena;
- não permite que o renderer fale diretamente com endpoints específicos do projeto.

O primeiro adaptador de referência pode ser VST, mas os testes do core devem funcionar com um backend fictício e com zero backend.

### C.1 Descoberta assistida de backends
A descoberta é uma camada neutra anterior à seleção de um adaptador; não é transporte nem autorização.

- O contrato v1 normaliza candidatos recebidos de fontes explicitamente selecionadas: endpoint manual, documentação selecionada, catálogo versionado, plugin ligado ou descoberta local opt-in.
- O normalizador é puro e não faz pedidos HTTP, varrimento de rede, autenticação, importação dinâmica, execução de comandos ou ativação.
- Endpoints remotos exigem HTTPS. HTTP só é aceite para loopback. URLs com userinfo, query ou fragment e esquemas WebSocket são recusados.
- Referências de origem são identificadores opacos; evidência usa códigos enumerados compatíveis com a fonte e deve ser verificada pelo provider. Campos arbitrários de credenciais, URLs e texto de credenciais em labels são recusados.
- Capacidades são declarações não confiáveis do candidato, não permissões. Mesmo `send_commands` não concede execução.
- `validated` exige sucesso independente de reachability, autenticação, compatibilidade do adaptador e snapshot.
- O modo inicial de qualquer backend permanece read-only. Uma descoberta nunca cria sessão, guarda credenciais ou liga automaticamente.
- Os conectores de fonte, probes consentidos e a interface de seleção humana são fases separadas e devem aplicar timeout, escopo visível e autorização explícita.


### D. Estado de runtime
Mantém o último snapshot, timestamp, ligação, estado de cada agente e eventos visuais. Distingue estado confirmado, desatualizado e desconhecido. A reconexão requer snapshot/resincronização antes de voltar a representar trabalho como confirmado.

### E. Simulação social
Motor local e independente que gera intenção visual: ir ao café, conversar, sentar, caminhar, olhar o relógio, ir à varanda e regressar ao posto. Opera apenas com dados de composição e regras visuais. Não tem API para criar tarefas, mudar estados reais ou executar comandos.

A simulação cede a prioridade a estados operacionais confirmados quando isso for necessário para legibilidade; nunca falsifica conclusão, progresso ou disponibilidade.

### F. Scene engine e renderers
O Scene Engine converte configuração e estado neutro numa cena lógica com zonas, caminhos, pontos de interesse, estações e posições. Renderers convertem essa cena em modos visuais distintos: painel/chat, 2D, pixel diorama, 2.5D/isométrico e 3D.

A cena lógica não deve ser acoplada ao estilo gráfico. O modo pixel diorama pode adotar o enquadramento e a linguagem visual do Diorama, mas deve preservar o modelo de configuração genérico.

### G. Editor
Interface orientada a objetos e propriedades, não a parâmetros gráficos internos. Operações comuns: adicionar, duplicar, renomear, mover, apagar, organizar e pré-visualizar. Avançado: dimensões, caminhos, regras sociais, limites de renderização e metadados.

O editor grava configuração versionada; não edita código-fonte nem controla diretamente a lógica do backend.

### H. Runtime/plataformas
A lógica central deve ser reutilizável em browser/desktop/mobile. A decisão final entre browser, PWA, Tauri, Capacitor ou outra embalagem depende de um protótipo medido e não deve contaminar o core. A experiência web responsiva deve ser a referência inicial até existir evidência contrária.

## 3. Contrato mínimo de backend

O contrato deve suportar, conceptualmente:

- `connect()` / `disconnect()`;
- `getSnapshot()` para sincronização inicial e após reconexão;
- fluxo de eventos de ligação, heartbeat, agente, tarefa e diagnóstico;
- timestamp e origem para cada snapshot/evento;
- indicador de estado desatualizado e razão de desconexão;
- declaração de capacidades;
- `sendCommand()` opcional, sujeito a capability, autorização, confirmação e resposta explícita;
- encerramento limpo de listeners e recursos.

Os nomes concretos e tipos serão definidos na implementação TypeScript; este documento fixa os comportamentos exigidos, não uma API prematuramente rígida.

## 4. Máquina de estados de ligação

Estados mínimos:
- `disconnected`: nenhuma ligação ativa;
- `connecting`: tentativa em curso;
- `connected`: transporte estabelecido;
- `synchronizing`: ligação reaberta, snapshot ainda não validado;
- `live`: snapshot/eventos válidos dentro do prazo de frescura configurado;
- `stale`: existe último estado, mas excedeu o prazo;
- `error`: falha conhecida com informação útil para diagnóstico.

A UI pode usar termos mais amigáveis, mas não deve fundir estados distintos. “Connected” por si só não significa que os dados operacionais estão sincronizados.

## 5. Regras de reconexão e estado desatualizado

1. Marcar o estado como desatualizado quando expira o TTL/heartbeat configurado.
2. Parar indicadores que possam ser interpretados como progresso operacional atual.
3. Permitir animação social local, com distinção visual discreta do estado real.
4. Após reconectar, entrar em `synchronizing` e obter snapshot antes de declarar o estado `live`.
5. Não inferir eventos ocorridos durante a desconexão.
6. Se o projeto suportar replay/event log, o adaptador pode recuperar eventos; caso contrário, mostrar que o histórico é incompleto.
7. Só uma capacidade de diagnóstico autorizada pode executar ações reais; a enfermaria visual é, por omissão, apenas uma representação.

## 6. Política da enfermaria/triagem

A política é configuração de projeto/adaptador, não uma regra universal codificada no renderer. Campos conceptuais: limiar de aviso, limiar de triagem, razão, confiança, origem e ação permitida. A ausência de heartbeat pode acionar um estado visual de triagem após o tempo definido; não autoriza automaticamente reiniciar processos, mover serviços ou isolar máquinas.

Se a ligação total estiver perdida, a UI pode apresentar “sem comunicação — diagnóstico pendente”. A recuperação real precisa de confirmação do backend.

## 7. Separação de threads e recursos

- O render loop nunca executa operações de rede bloqueantes.
- O adaptador usa operações assíncronas e timeout.
- Eventos recebidos são normalizados antes de entrar no estado visual.
- O renderer pode ser reiniciado sem perder a fonte autoritativa; após reiniciar, recarrega configuração e snapshot.
- A simulação social deve ter orçamento de CPU e poder reduzir taxa de atualização/animações.
- Falhas de asset/modelo substituem-se por placeholder acessível, sem crash global.
- A observabilidade do Office Kit não deve ser confundida com telemetria do backend.

## 8. Segurança

- Nenhum segredo em JSON de escritório, logs visuais, URL de asset ou exportação.
- Não executar código incluído em configuração.
- Validar e limitar assets importados; preferir formatos e fontes explicitamente autorizados.
- Comandos perigosos exigem capacidade declarada e autorização pelo anfitrião; a UI confirma o resultado real.
- CORS, autenticação, armazenamento e transporte são responsabilidade do adaptador/host, não de hacks no renderer.

## Instalação independente, propriedade e privacidade

O Office Kit é um produto instalável/licenciável para utilização independente. Cada instalação pertence ao respetivo proprietário/cliente e mantém o seu próprio espaço privado: configuração do escritório, edifícios, pisos, departamentos, salas, avatares, assets, preferências e dados locais. Não existe partilha, sincronização, diretório central de utilizadores ou ligação entre instalações por omissão. Uma instalação deve funcionar integralmente em modo local, sem conta central, backend externo ou ligação à Internet, salvo funcionalidades opcionais que dependam explicitamente de serviços externos.

A ligação a um backend é uma decisão explícita do proprietário e é configurada separadamente da seleção de adaptador. Não há descoberta, emparelhamento, telemetria ou conexão automática. Cada integração externa exige identificação do destino, autenticação/autorização própria e consentimento do proprietário. Dados de uma instalação nunca são enviados para outra instalação ou para o fornecedor do Office Kit por defeito. Exportações, cópias de segurança e sincronização futura são ações explícitas e controladas pelo proprietário. A arquitetura comercial deve suportar licenças/cópias independentes sem transformar o fornecedor do Office Kit num operador obrigatório da infraestrutura do cliente.

## 9. Versionamento e compatibilidade

- Configurações possuem `schemaVersion`.
- Migrações são puras, testadas e não destrutivas.
- Eventos e adaptadores são versionados separadamente da cena quando necessário.
- Mudanças incompatíveis têm migração e nota de release.
- Um renderer antigo pode recusar um schema futuro com erro claro em vez de o reinterpretar silenciosamente.

## 10. Testabilidade

A arquitetura exige testes para:
- configuração válida/inválida e migrações;
- execução com backend ausente;
- perda de ligação, TTL e reconexão;
- evento duplicado/fora de ordem;
- simulação social sem chamadas operacionais;
- isolamento de erro do renderer;
- capacidades e comandos não autorizados;
- enquadramento em retrato/paisagem e ecrãs estreitos;
- acessibilidade de rótulos, foco e navegação;
- custo de CPU/memória com elenco e mobília crescentes.


## 11. Contrato de estado runtime (v1 — implementação inicial)

O módulo `packages/scene-engine/src/runtime-state.mjs` normaliza snapshots neutros sem dependências de renderer ou de backend específico. O snapshot exige `schemaVersion: 1`, `sourceId`, `snapshotId`, `generatedAt`, `connectionState`, `synchronized`, listas de agentes e tarefas. Os estados de agente e tarefa são limitados a vocabulários explícitos; valores desconhecidos são rejeitados em vez de reinterpretados.

A função `normalizeRuntimeSnapshot(snapshot, { now, ttlMs })` deriva `live` apenas para um snapshot fresco, sincronizado e sem erro de ligação. Dados expirados ou com timestamp futuro são `stale`; após reconexão sem sincronização ficam `synchronizing`. Em qualquer estado não-live, os estados apresentados de agentes/tarefas tornam-se `unknown`, preservando o valor de origem apenas em `sourceStatus` para diagnóstico. `authoritativeStateVerified` é falso salvo em `live`.

**Limite de segurança:** o módulo valida estrutura e frescura, mas não autentica `sourceId` nem prova que a origem é confiável. O adaptador anfitrião tem de autenticar/autorizá-la antes de fornecer snapshots. Não existe ainda transporte, adaptador VST, heartbeat real ou execução de comandos.


## 12. Controlador de sessão runtime (incremento inicial)
`packages/scene-engine/src/runtime-session.mjs` fornece uma máquina de estados determinística para os adaptadores. O anfitrião chama `connect()`, `transportConnected()`, `receiveSnapshot()`, `heartbeat()`, `checkHealth()`, `disconnect()` ou `fail()`. O módulo não abre sockets nem executa comandos.

A sessão só declara `live` quando existe snapshot estruturalmente válido, sincronizado e dentro do TTL e quando o heartbeat permanece dentro do prazo. Perda de heartbeat, erro e desconexão ocultam estados operacionais confirmados. A reconexão regressa a `synchronizing` até chegar um novo snapshot fresco. O controlador não autentica a origem: isso é obrigatório no adaptador anfitrião antes de fornecer dados.


## Simulador genérico de runtime
`packages/scene-engine/src/runtime-simulator.mjs` fornece um backend fictício executável sobre `RuntimeSession`. Emite snapshots neutros e regista eventos sequenciados para testes de ligação, sincronização, heartbeat, perda de comunicação, erro e reconexão. Não abre sockets, não descobre endpoints, não guarda credenciais e não executa comandos.

IDs de snapshot duplicados são ignorados pelo simulador. Snapshots antigos continuam sujeitos à validação de frescura do contrato; não podem restaurar estado operacional confirmado. O simulador serve para testar o Office Kit isoladamente e não constitui um adaptador de produção nem uma implementação de descoberta plug-and-play. Office Kit não tem backend obrigatório: futuras integrações serão adaptadores opcionais selecionados explicitamente.


## Contrato público de adaptadores — versão inicial
`packages/scene-engine/src/adapter-contract.mjs` define API v1 neutra, valida métodos obrigatórios, metadados e capacidades permitidas. A capacidade padrão é apenas `read_state`; `send_commands` não é assumida nem ativada por omissão. O envelope de eventos exige origem, sessão, sequência, timestamp, tipo e payload. Eventos duplicados/fora de ordem e eventos expirados/futuros são recusados. A validação estrutural não autentica a origem nem substitui a autorização do anfitrião.


## Gateway de adaptadores
`packages/scene-engine/src/adapter-gateway.mjs` liga apenas um adaptador explicitamente fornecido à sessão neutra. Valida o contrato, liga o adaptador, obtém snapshot inicial, subscreve eventos, filtra eventos repetidos/fora de ordem/expirados e limpa a subscrição ao desligar. Não descobre adaptadores, não executa comandos e não autentica por si só; o anfitrião tem de estabelecer identidade e autorização antes de fornecer o adaptador.


## Catálogo explícito de adaptadores — incremento inicial
`packages/scene-engine/src/adapter-catalog.mjs` mantém em memória apenas adaptadores fornecidos explicitamente pelo anfitrião. Valida o contrato, rejeita IDs duplicados, permite listar/filtrar capacidades e selecionar um adaptador por ID com requisitos de capacidade. Não pesquisa rede/disco, não importa código e não liga adaptadores. A seleção devolve o objeto registado; a ligação continua a ser responsabilidade explícita do anfitrião através do gateway.

## 12. Adaptador genérico de demonstração (incremento de referência)

O módulo packages/scene-engine/src/generic-demo-adapter.mjs fornece uma implementação de referência do contrato v1 para testar o caminho catálogo → gateway → sessão. Mantém agentes/tarefas em memória, publica snapshots/eventos com sequência e timestamp determinísticos e permite simular heartbeat, alteração de estado e falha de transporte.

O adaptador não abre sockets, não descobre fontes, não importa código, não guarda credenciais e não executa comandos. Declara apenas read_state, read_agents e read_tasks.

A instanciação e o registo continuam a ser responsabilidade do host. O host deve autenticar a origem e autorizar explicitamente as capacidades antes de registar/selecionar/passar qualquer adaptador ao gateway. A identidade sourceId validada pelo gateway é uma verificação de consistência do envelope, não autenticação criptográfica.

O adaptador é uma ferramenta de demonstração/teste e não é um transporte de produção. Eventos de agente/tarefa são refletidos por snapshots completos, para que o RuntimeSession continue a consumir uma única representação autoritativa e validada.



## Avatar Studio — arquitetura e requisitos

O Avatar Studio é uma camada de autoria visual independente do backend e do renderer específico. Cada Avatar é uma entidade de configuração com identidade estável, nome apresentado, função, departamento, perfil visual, assets e preferências de animação. O avatar não é o agente de backend: a associação entre Avatar visual e Agent/runtime é explícita, opcional e substituível sem perder a identidade visual.

### Tipos e apresentação
O catálogo inicial deve incluir apresentação humana masculina, humana feminina, robótica masculina, robótica feminina e robótica/neutra personalizável. A classificação é uma escolha de apresentação visual, não uma regra sobre voz, função, competências ou comportamento. Deve ser possível criar estilos adicionais sem alterar o contrato base.

### Personalização
As propriedades configuráveis incluem, conforme suportado pelo modelo/renderer: cabelo (corte, comprimento, penteado e cor), olhos (cor e formato), rosto, sobrancelhas, barba/bigode, tom de pele, corpo/proporções, roupa, calçado, acessórios, materiais, paleta e animações. Os controlos devem adaptar-se ao tipo de avatar; opções indisponíveis não devem aparecer como se fossem suportadas.

### Fotografia de referência
O utilizador pode opcionalmente fornecer uma fotografia para criar uma representação visual semelhante. O fluxo deve permitir escolher estilo (realista, 3D, ilustração, futurista/robotizado), gerar uma proposta, ajustar traços e aprovar antes de guardar. A fotografia é dado privado: consentimento explícito, processamento através de fornecedor/serviço opcional e claramente identificado, sem envio automático a backends de agentes; retenção da fotografia original desligada por omissão; opção para apagar original e derivados. O Office Kit não deve prometer semelhança perfeita nem exigir fotografia para criar um avatar. A funcionalidade depende de um pipeline de geração/edição de imagem que ainda terá de ser selecionado e integrado.

### Assets, portabilidade e segurança
Guardar no documento de configuração apenas referências/IDs de assets e propriedades; assets podem ser empacotados no bundle exportado ou referenciados por biblioteca autorizada. Validar formato, tamanho, dimensões e conteúdo dos ficheiros importados; não executar conteúdo ativo. Exportação deve permitir incluir os assets necessários, respeitando licenças. Deve ser possível substituir o modelo/renderer mantendo o perfil lógico do avatar e recorrer a um placeholder acessível quando um asset não está disponível.

### Separação e desempenho
O avatar visual não é prova de identidade real nem de atividade operacional. Estados de trabalho vêm exclusivamente do runtime verificado; animações locais continuam marcadas como simulação. Modelos detalhados devem ter níveis de detalhe e fallback para dispositivos modestos. O Avatar Studio deve funcionar offline para edição de modelos e presets que já estejam instalados; geração a partir de fotografia pode exigir serviço externo opcional.

## Distribuição gráfica adaptativa e catálogo universal de avatares

O Office Kit deve distribuir os modos visuais em camadas independentes e progressivas. A escala de referência vai de interface/chat e representação 2D leve, passando por diorama/pixel art e 2.5D/isométrico, até 3D avançado e apresentação realista/cinemática. A camada de domínio, a configuração do escritório e a identidade dos avatares não dependem de um renderer específico.

Na instalação/primeira execução, um avaliador de capacidades verifica plataforma, sistema operativo, arquitetura, memória disponível, GPU/API gráfica, suporte a aceleração, armazenamento e limites térmicos/performance quando mensuráveis. Com base num manifesto de compatibilidade versionado, o instalador instala apenas os runtimes, renderers e pacotes de assets que a máquina suporta. Deve instalar todos os níveis compatíveis, não apenas o nível máximo detetado. A avaliação não pode prometer desempenho com base apenas no nome/modelo do dispositivo: deve combinar capacidades declaradas, testes curtos e limites conservadores.

A seleção automática escolhe inicialmente o nível mais alto que passe os critérios de compatibilidade e desempenho. O utilizador pode sempre descer manualmente para qualquer nível inferior instalado e voltar a ativar o automático. Não se tenta carregar um renderer incompatível; a transição para fallback deve preservar a sessão, a composição do escritório e a identidade dos avatares. O sistema pode recomendar a instalação de um nível adicional quando necessário, mas a instalação de componentes opcionais deve ser transparente e autorizada pelo proprietário.

O catálogo lógico de avatares é universal entre modos. Um Avatar mantém o mesmo ID, nome, perfil, associação a Agent e histórico visual, podendo disponibilizar variantes de asset/LOD para diferentes renderers. Se a variante 3D não estiver instalada, usa-se a variante 2D/placeholder compatível; não se remove o avatar do catálogo. Os tipos humano, robótico, neutro e personalizados devem estar disponíveis em todos os modos na medida em que existam assets compatíveis. Os assets de maior qualidade são instalados apenas quando o dispositivo os suporta e o pacote foi selecionado/validado.

O manifesto de pacotes deve declarar dependências, plataformas, APIs gráficas, memória mínima recomendada, tamanho, versão, hash, licença e níveis de fallback. Atualizações e remoções não podem apagar perfis/configurações do utilizador. A falta de um pacote nunca deve impedir o arranque do modo mais simples.

## Rede privada de escritórios e organização multi-computador

Uma instalação isolada é o modo padrão e deve funcionar sem comunicar para fora. Porém, instalações pertencentes ao mesmo proprietário/organização podem ser agrupadas numa rede privada explícita, por exemplo numa LAN doméstica ou empresarial. Privacidade significa ausência de comunicação externa e de partilha com terceiros por omissão; não significa proibir comunicação entre nós que o proprietário autorizou dentro do seu próprio domínio de confiança.

Cada computador pode executar o seu próprio Office Kit e representar o departamento, edifício, unidade ou conjunto de agentes local. Um Office Kit central/unificado pode agregar as representações de vários nós autorizados e apresentar uma cidade/campus com vários edifícios. Os escritórios locais continuam operacionais e autónomos; a vista unificada é uma projeção agregada, não uma autoridade que substitui os backends locais.

A federação é opcional, explicitamente configurada e limitada a pares/nós aprovados. Não existe descoberta pública, emparelhamento automático com organizações desconhecidas, relay central obrigatório, cloud account obrigatória ou comunicação para fora por omissão. O onboarding de cada nó exige identidade de instalação, confiança mútua, autenticação forte, autorização por organização/departamento/capacidade e revogação. A identidade de instalação não deve ser confundida com sourceId estrutural dos eventos. Credenciais e chaves ficam fora da configuração exportável e nunca são enviadas ao renderer.

O protocolo entre nós deve transportar apenas os dados necessários à visualização e coordenação autorizada: identidade estável do nó, catálogo de departamentos/edifícios, avatares e respetivas associações, estados operacionais verificados, eventos com sequência/timestamp, heartbeat e capacidades. Comandos ou ações operacionais não são implicitamente permitidos pela federação visual; exigem autorização explícita do backend anfitrião e confirmação do resultado. Em falha de rede, o nó local continua a funcionar e a vista agregada marca os dados remotos como atrasados/desconectados, sem inventar atividade atual.

A cidade virtual pode representar deslocações e encontros entre edifícios, mas estas animações são apenas visuais. A transferência real de agentes/tarefas entre departamentos ou computadores só pode ser mostrada como confirmada quando o sistema operacional autoritativo a confirmar. A simulação social nunca cria migrações, tarefas ou comunicações reais.

A separação de dados deve ser por organização e por nó. Um utilizador pode ter vários escritórios pessoais isolados ou criar uma organização privada com vários nós autorizados; estes cenários não devem misturar dados. Exportação, backup, migração, sincronização e federação são operações/configurações explícitas, controladas pelo proprietário.

## Descoberta automática e conectividade privada entre nós

A federação de escritórios deve abstrair descoberta, autenticação e transporte em providers independentes. O utilizador escolhe uma organização e aprova o emparelhamento; não deve introduzir IPs, portas, DNS ou comandos de rede. “Automático” significa descoberta e reconexão depois de uma autorização inicial explícita — nunca aceitar automaticamente qualquer máquina que encontre.

### Estratégia de ligação por níveis

1. **LAN local (provider mDNS/serviço local):** procurar anúncios Office Kit na rede local, limitados a metadados mínimos. A descoberta apenas apresenta candidatos; não concede acesso. Confirmar a identidade criptográfica do nó e exigir aprovação do proprietário/administrador antes de aceitar a associação.
2. **Overlay privado existente (provider Tailscale):** detetar de forma opcional se o cliente Tailscale está instalado e ligado. Usar nomes MagicDNS/identidade de dispositivo quando disponíveis, sem pedir ao utilizador para copiar IPs. O Office Kit não deve incluir credenciais administrativas Tailscale, gerar auth keys com segredos embutidos, nem alterar o tailnet sem consentimento. Se não estiver configurado, apresentar um fluxo assistido que abre o login/consentimento oficial; não alegar que consegue configurar silenciosamente a conta do utilizador.
3. **Rendezvous hospedado pela organização (provider opcional):** um serviço HTTPS com slug/nome próprio da organização regista leases temporárias de presença e troca apenas metadados de descoberta, chaves públicas, capacidades autorizadas e informação de conectividade necessária. Clientes fazem ligações de saída; não requer IP público fixo nem portas de entrada. O serviço não recebe snapshots completos, prompts, histórico de agentes ou dados do escritório.
4. **Transporte entre nós:** preferir overlay privado aprovado (Tailscale ou equivalente); caso exista um transporte P2P seguro suportado, tentar ligação direta; usar relay apenas se explicitamente habilitado e com política/retensão claras. Um rendezvous por si só não transporta tráfego entre máquinas atrás de NAT.
5. **Modo local degradado:** se não houver transporte disponível, manter o nó operacional localmente e marcar os outros nós como disconnected/stale. Não fingir sincronização nem enfileirar comandos perigosos para execução posterior sem política explícita.

### Vercel e hosting

Vercel pode alojar o portal de onboarding, o diretório/rendezvous HTTPS e APIs curtas de registo/heartbeat. WebSockets estão atualmente disponíveis em Vercel Functions, mas as ligações têm limites de duração e o estado não é partilhado automaticamente entre instâncias; persistência/coordenação distribuída requer armazenamento externo apropriado. Por isso, Vercel não deve ser tratado como túnel privado, VPN ou relay de tráfego bruto. Se for necessário relay contínuo, usar um serviço de relay dedicado e documentar custo, região, limites e modelo de privacidade. O deploy pode ser gerado para a conta/infraestrutura do cliente, ou fornecido como serviço opcional; nenhum dos dois pode ser obrigatório para o modo standalone.

### UX de onboarding sem conhecimento técnico

- Primeiro arranque: opção recomendada **“Ligar computadores da minha organização”**, com explicação simples do alcance e dos dados partilhados.
- Deteção automática: procurar primeiro LAN e instalações Tailscale existentes; mostrar estado e próximo passo em linguagem simples.
- Se ainda não existir rede privada entre locais: oferecer “Usar Tailscale” (abrir instalação/login oficial) ou “Criar diretório privado da organização” (deploy guiado de rendezvous). Não pedir tokens, chaves de API ou IPs manualmente em fluxos normais.
- Mostrar claramente o proprietário/organização, o nó que pede acesso, as permissões pedidas e os departamentos/capacidades a expor. A associação remota exige aprovação explícita; revogação deve ser simples.
- Não armazenar credenciais administrativas de fornecedores no cliente. Segredos de deploy ficam no ambiente seguro do provider/conta do cliente. Nunca colocar segredos no bundle desktop/mobile, no repositório ou na configuração exportada.

### Identidade, autorização e frescura

Cada instalação cria uma identidade criptográfica de nó e uma identidade de organização. O rendezvous emite apenas convites/leases limitados; a confiança final é estabelecida por prova criptográfica e aprovação. Usar credenciais de curta duração, rotação/revogação, autorização granular por nó, departamento e capacidade, sequência monotónica de eventos, timestamps, heartbeats e limites contra replay. Não usar nome de máquina, slug ou sourceId como prova de identidade. O serviço de descoberta não pode autorizar comandos: o backend anfitrião continua a validar toda a ação.

### Providers e testes

O core expõe interfaces neutras para `DiscoveryProvider`, `PrivateTransportProvider` e `OrganizationDirectoryProvider`. Providers LAN, Tailscale e rendezvous/cloud são opcionais e intercambiáveis; nenhuma dependência de VST, DGM-MAT, Vercel ou Tailscale entra no core. Testar descoberta com nomes/IPs dinâmicos, colisões, nós não confiáveis, replay, expiração, revogação, perda de Internet, NAT/relay, reinício de nós, organização errada e isolamento total entre tenants.
 
## Primeiro incremento executável da federação — contratos v1

O módulo `packages/scene-engine/src/federation-contract.mjs` fornece validadores puros e interfaces abstratas para descoberta, transporte privado e diretório de organização. O contrato valida descriptors públicos de nó (incluindo fingerprint SHA-256), capabilities, hints LAN/Tailscale/HTTPS/relay, leases temporárias limitadas e envelopes de evento schema v1 com sessão e sequência. Não executa I/O nem concede confiança ou autorização. A validade do fingerprint só se torna prova de identidade quando um futuro handshake criptográfico demonstrar posse da chave correspondente; neste incremento é apenas metadado validado. Nenhum provider concreto ou conectividade de rede foi implementado.


## Identidade criptográfica de nó — fronteira inicial

`packages/scene-engine/src/node-identity.mjs` introduz `NodeIdentityManager` e a interface `NodeKeyStoreProvider`. Cada nó tem escopo de organização/identificador, algoritmo explícito (`Ed25519` ou `ECDSA-P256-SHA256`), chave pública codificada e fingerprint SHA-256. A prova de posse assina um desafio com nonce aleatório, audiência e janela temporal curta (máximo 60 segundos); a verificação usa a chave pública e o algoritmo declarado, sem downgrade implícito. Rotação cria uma nova geração e revogação remove a chave privada através do provider. O armazenamento da chave privada e dos metadados é injetado, não acoplado ao core.

`EphemeralEd25519KeyStore` e `EphemeralP256KeyStore` são providers efémeros de referência para testes: não persistem chaves entre reinícios e não devem ser usados em produção. `WindowsCngP256KeyStore` usa um helper .NET nativo para criar chaves ECDSA P-256 persistentes e não exportáveis no Microsoft Software Key Storage Provider, com nomes opacos delimitados pelo installation ID. A proteção é OS/software-backed; o provider declara explicitamente `hardwareBacked=false` e não afirma TPM. A integração real é executada no runner Windows CI; instalador, desinstalador e PC físico continuam por validar. Os providers de macOS, Linux, Android e browser continuam por implementar. A existência de uma prova válida demonstra posse da chave para aquele desafio, mas não substitui aprovação do proprietário nem autorização por organização/capacidade. Este módulo não faz rede, descoberta ou sincronização.


## Edições de produto e instalações pessoais

O produto mantém um único core e três perfis de distribuição/configuração: **Universal** (público, sem dependências de backend), **DGM-MAT** (pessoal, adaptador permitido `dgm-mat`) e **VST** (pessoal, adaptador permitido `vazao-sovereign-trader`). As edições pessoais não são forks do core: são perfis privados que podem incluir adaptadores fornecidos separadamente.

Cada instalação recebe `installationId` e `storageNamespace` próprios. O utilizador pode instalar DGM-MAT e VST na mesma máquina, mantendo configuração, credenciais, dados, memória, avatares e logs isolados. A versão Universal não inclui nem depende dos adaptadores pessoais. Os adaptadores continuam sujeitos ao contrato público, autenticação do anfitrião, consentimento explícito e permissões concedidas.

Os perfis não estabelecem ligações automaticamente. O estado inicial é não configurado; a ligação requer ação explícita do proprietário. O modo inicial dos adaptadores é leitura. A existência do perfil DGM-MAT/VST não significa que o respetivo adaptador ou protocolo de integração já esteja implementado.


### Entrypoints por plataforma
O entrypoint genérico `packages/scene-engine/src/index.mjs` é browser-safe e não deve importar módulos que dependam de APIs Node ou de sistema operativo. Providers nativos são expostos por entrypoints específicos, como `packages/scene-engine/src/windows.mjs`; aplicações web e a edição Universal não devem importar esse entrypoint. O host de cada plataforma injeta explicitamente o provider adequado. Esta separação evita que dependências nativas contaminem o runtime visual/browser.


## Gateway de runtime — sequencia e sincronização fail-closed
`AdapterGateway` recebe apenas o adaptador explicitamente selecionado pelo host. A subscrição é instalada antes da leitura do snapshot inicial e os eventos iniciais são guardados numa fila limitada; só são processados depois do snapshot. A bridge fixa a identidade da origem ao `metadata.id` do adaptador e mantém uma única sessão de eventos até desconexão/religação. Lacunas de sequência, mudança de sessão sem reconnect, overflow da fila e eventos incrementais agent/task ainda sem contrato de patch retiram a autoridade do runtime (fail-closed). Heartbeats não elevam um estado não sincronizado a live. Autenticação, autorização, credenciais e transporte continuam responsabilidade do host; não há descoberta nem dispatch de comandos.


## 13. Windows node identity runtime boundary

The Windows-only entry point `packages/scene-engine/src/windows.mjs` exposes `createWindowsNodeIdentityRuntime`. It composes the native `WindowsCngP256KeyStore` with SQLite-backed public identity metadata and one-time challenge replay storage. The browser-neutral entry point must not import this module or its Node/.NET dependencies.

The factory receives a host-owned SQLite adapter, installation ID and published CNG helper path. It does not open or secure the database file, create Windows ACLs, encrypt or back up the database, install/update/remove the helper, or manage process lifecycle. The host must provide these controls and must preserve the same installation scope when reopening the runtime. Private keys remain in the Windows CNG provider; SQLite stores public metadata and opaque handles only. Microsoft Software KSP is OS-protected and software-backed, not TPM/hardware-backed.

PR #46 validated create/prove, SQLite close/reopen, manager recreation, identity persistence, challenge replay rejection and revocation on a Windows CI runner. The separate PR #44 CNG test validates key persistence across helper processes. Neither test is a full host-process/system restart or physical-PC installation test. Until the native host and installer exist, this factory is a platform integration component, not an installable Office Kit product.

## 14. Windows local host composition root
O pacote `packages/windows-host` fornece o primeiro host local executável para Windows. É separado do core e do entrypoint browser-neutral. O host cria um diretório por instalação, restringe ACLs ao utilizador atual e SYSTEM, guarda um installation ID estável, impede instâncias concorrentes, abre SQLite local e compõe o runtime CNG já existente.

O helper só é aceite quando a assinatura Authenticode é válida. O host reconcilia a identidade antes de reportar health e encerra a base de dados/lock de forma explícita. O arranque não cria identidade, não inicia listeners, não descobre backends e não executa comandos remotos. As operações de identidade são ações locais explícitas.

O CLI depende de Windows e Node.js 22.5+ (`node:sqlite`). A implementação não inclui ainda instalador, certificado de release, serviço Windows, UI, atualização/rollback ou backup/restore. O helper gerado no CI ainda não tem assinatura confiável; por isso, os testes injetam o verificador e não alegam que o artefacto CI pode ser executado pelo host de produção.
## Office Health & Recovery, Social Simulation and Adaptive Rendering

The architecture separates five authorities:
- SocialSimulationEngine owns local, non-operational avatar behavior when no confirmed backend work is available.
- BackendActivityEngine owns only fresh snapshots/events/progress supplied by the selected adapter.
- OfficeHealthRecoveryEngine currently provides host-injected layered diagnostic probes, evidence classification, redaction and a bounded per-call runner for explicitly supplied local recovery actions. Durable incident persistence is delegated to a host-supplied IncidentStore; the bundled InMemoryIncidentStore is reference/test-only.
- AdaptiveRenderingEngine is the target authority for rendering a shared scene/behavior model through advanced 3D, low-poly, pixel or minimal renderers. The current increment adds a resource-policy module, not production renderers, device telemetry or host integration.
- OfficeStateManager is currently a pure state-arbitration module that prevents simulated activity from being represented as backend work; host/UI integration remains pending.

### Failure attribution and recovery
Diagnostics are host-injected and may probe the Office Kit runtime, adapter, transport/network and backend only through explicitly authorized read-only checks. Results carry evidence, timestamps, confidence and classification. In the current implementation, deterministic probe failures are classified as probable; timeouts, thrown probe errors and invalid results remain indeterminate. There is not yet a probe contract that can establish a positively confirmed root cause. A timeout or missing response alone never proves which party failed. The incident-store interface supports append/update, but the included InMemoryIncidentStore is ephemeral and reference/test-only: durable SQLite persistence, tamper resistance and support-export integration remain pending. Recovery actions are injected by the host, restricted to named local scopes and capped per invocation; cross-invocation rate limiting and idempotency are not yet implemented. The engine requires a fresh, consistent snapshot before it reports recovery, but concrete configuration validation, endpoint rediscovery, adapter restart and session renewal are not yet integrated. It cannot rotate user credentials, bypass authentication, issue backend writes or restart external services without explicit authorization.

### Simulation/rendering separation
Social simulation uses variable pseudo-random decisions and durations, route/interaction constraints and optional seeded randomness for reproducible tests. It runs independently from the render loop and backend transport. A low frame rate must not freeze behavior decisions. Renderer tiers alter visual fidelity and resource cost only; they do not remove semantic actions. Runtime profiling uses hysteresis and a manual override, with independent renderer/backend resource budgets. Simulated state remains visibly labelled and is never used as evidence of task execution or completion.

## Universal portable Windows bundle module boundary

The portable Windows bundle is a Universal host artifact. Its builder copies an explicit allowlist of backend-neutral scene-engine modules (`windows.mjs`, `windows-node-identity-runtime.mjs`, `node-identity.mjs`, `sqlite-node-identity-metadata-store.mjs`, `node-identity-challenge-store.mjs`, `windows-cng-p256-keystore.mjs`, `resource-policy.mjs`, `sqlite-office-incident-store.mjs`, `office-health.mjs`) and the Windows-host modules (`cli.mjs`, `hardware-capabilities.mjs`, `installation-lifecycle.mjs`, `sqlite-installation-lifecycle-store.mjs`, `secret-vault.mjs`, `index.mjs`). It does not copy the generic `scene-engine/src/index.mjs`, the DGM-MAT adapter/session provider or VST modules. The bundle manifest records this list and the E2E test asserts exact file-set equality.

The portable bundle and the three edition tarballs now have independent explicit allowlists and file-set tests. `packages/scene-engine/src/index.mjs` remains backend-neutral. DGM-MAT adapter/session/Windows composition is included only by the DGM-MAT allowlist and its `./windows-host/dgmat` export; Universal and VST exclude those DGM-specific modules. The generic `packages/windows-host/src/secret-vault.mjs` is included in all editions because it provides a backend-neutral OS-keystore primitive and contains no backend routes or DGM/VST credential semantics. These are source-package and portable-bundle boundaries, not OS installers or proof of production readiness.

## Edition packaging boundary — PR #56 implementation

The generic `packages/scene-engine/src/index.mjs` is backend-neutral and must not re-export personal backend adapters. DGM-MAT has dedicated `dgmat.mjs` and `dgmat-windows-host.mjs` entrypoints, included only in the DGM-MAT package allowlist. VST has dedicated `vst.mjs` and `vst-windows-host.mjs` entrypoints, included only in the VST package allowlist. Universal excludes both personal adapters; DGM-MAT excludes VST; VST excludes DGM-MAT. The VST adapter status is `read_only_snapshot_plus_restricted_assistant_message_preview`: the fixed assistant route may submit research/chat but cannot control PAPER or trading. Source implementation and package isolation do not establish live backend compatibility or production readiness.

`build-edition.mjs` stages a per-edition allowlist in a temporary directory before `npm pack`, and tests inspect the produced tarballs. PR #77 was merged on 2026-11-12 as `d0bcd59055202e7a845bb2b103cf91c72597a1b2`. Its final PR HEAD `fe811f4d8b44ae81b4294bd2e108065212176bde` passed CI run #43226023576: Node 22 and Node 26.13.1 on Linux/Windows, all three isolated source-package builds, Windows native CNG/persistence/identity checks and portable bundle E2E. Visual regression run #43226023574 passed on Node 26.13.1. The visual and manual edition workflows now use Node 26.13.1. All packages retain the `>=22.5.0` engine floor; `node:sqlite` remains Experimental on Node 22 and Stability 1.2 — Release Candidate on Node 26, so API maturity and a future engine-floor decision remain open. These are source packages and CI validations, not OS installers or physical-device validation.

### SQLite incident update concurrency
The Windows host injects an installation-scoped SqliteOfficeIncidentStore. Read/modify/write updates require a transaction provider exposing BEGIN IMMEDIATE, and each incident carries a monotonic revision used for compare-and-set consistency. Revision is concurrency control only, not tamper evidence. Append-only history, keystore-backed MAC/signature chain, chain verification, crash/power-loss recovery and owner-consent export remain separate requirements.


## DGM-MAT Windows host composition and bootstrap secret boundary — 2026-11-11

The generic Windows host exposes `createSecretStore(namespace)`; it does not know DGM-MAT routes or credentials. The underlying `WindowsCngSecretVault` stores only an authenticated ciphertext envelope in the installation SQLite database. A random AES-256-GCM data key encrypts each value; RSA-OAEP-SHA256 wraps that data key with a separate, installation-and-namespace-scoped, non-exportable CNG private key. Associated data binds the envelope to installation ID, namespace and secret name. The node-identity ECDSA key is never reused.

The CNG private key is user-scoped Microsoft Software KSP, reports `os-protected` and `hardwareBacked=false`, and is not claimed to be TPM-backed. The helper checks the RSA algorithm and `ExportPolicy.None` before exposing the public key or decrypting a wrapped data key. The native helper remains subject to the host's Authenticode publisher pin.

`createWindowsDgmMatHost` is a DGM-MAT-only entrypoint, included only in the DGM-MAT edition. Provisioning/removal requires explicit owner consent; connecting is an explicit call; the adapter remains GET-only/read-only. The host reports backend operational state as `unverified` because the source timestamp is mutation-time evidence, not a heartbeat. Universal and VST contain the generic vault primitive but not the DGM-MAT composition or bootstrap credential flow. Windows CI native integration and live/physical validation remain separate gates.

The generic CNG vault is deliberately non-portable at the private-key layer: its wrapping key is scoped to the current Windows user profile, installation and namespace, and is non-exportable. Copying the SQLite database without that matching key cannot recover a secret; cross-profile restore must use explicit re-enrolment until a tested recovery design exists.

### Incident journal — keystore-backed event authentication
The SQLite incident journal keeps its SHA-256 event chain for ordering/corruption checks and adds a separate append-only HMAC-SHA-256 record per event. Each MAC covers a domain separator, installation ID, sequence, event hash and previous MAC. Verification fails closed if a MAC is missing, reordered, associated with another key ID, or invalid. MAC records have SQLite update/delete rejection triggers.

On Windows, the host requires the journal key before incident reads/writes. A random 256-bit key is provisioned in the incident.journal namespace through WindowsCngSecretVault and retrieved from the current-user Windows CNG Software KSP. SQLite stores only the existing encrypted secret envelope and event MACs. If a journal already has MAC records but the protected key is missing, startup fails closed; it must not silently create a replacement key.

Existing unkeyed SHA-256 journals are verified and then MACed during the first keyed activation. This establishes a baseline at activation time; it cannot prove the historical database was never modified before that point. The MAC key is profile-scoped and requires the same Windows user profile for recovery. There is no external monotonic anchor, so rollback/truncation to an older internally valid database state is not detected. The feature provides tamper evidence against database-only modification while the original key remains available, not absolute tamper resistance against a local administrator or compromised OS. PR #75 adds a bounded storage-layer keyring: each historical MAC is verified with the provider identified by its stored key ID, while new events use one explicitly selected active key and historical MAC rows are never rewritten. Host-managed CNG key provisioning/rotation, owner authorization, safe retirement of old keys, cross-profile recovery and an external monotonic anchor remain separate work.


## VST read-only adapter boundary — 2026-11-12

The VST edition exposes `VstReadOnlyAdapter` through `./scene-engine/vst` and the Windows composition `createWindowsVstHost` through `./windows-host/vst`. The adapter is deliberately restricted to authenticated loopback HTTP `GET /observer/summary` on port 8765, with the `X-Token` header, redirects rejected and no remote endpoint support. Its only capability is `read_state`; it does not expose commands, trading operations or backend writes.

The VST host accepts an owner-approved control token for the active session only. The token is held in process memory, sent only in the `X-Token` header, and is never persisted to the generic CNG vault or renderer storage. Disconnect, authentication rejection, and close clear the in-memory reference and abort active requests. JavaScript strings cannot be reliably zeroized; this is reference cleanup, not guaranteed RAM erasure. Authentication failure (401), scope denial (403), and connectivity failure are exposed as separate states. The only write-capable route is the fixed `/assistant/message` bridge, which is restricted to chat/status/research and never exposes arbitrary HTTP methods or paths.

The adapter accepts observer data only when the response envelope has `ok === true`, then maps only bounded fields. Failed or malformed observer envelopes suppress the supplied status/count/health values and remain synchronizing. Agent and task arrays remain empty because the observer contract does not establish individual agent/task activity. `REAL` is reported as a mode value only; `executionAuthorized` and `allowRiskBearingActions` remain false. `runtimeReadiness` remains `unverified`. The `updated_at_ms` field is treated as the last observer publication time, not proof of engine readiness. Stale, future or missing timestamps do not produce an authoritative synchronized snapshot.

Each connection has a fresh session UUID and generation. One bounded deadline covers token retrieval, fetch and JSON body parsing. Disconnect and a newer connection attempt abort the prior token-provider/fetch signal; late events from an old generation are discarded. This is cooperative cancellation: injected providers and transports must honor the AbortSignal.

Unit tests use injected token providers and fake fetch responses. Edition tarball tests verify that only the VST package contains the VST adapter/host composition. VST host tests verify memory-only token lifecycle, authenticated GET snapshots, fixed assistant POST routing, request ID preservation, PAPER-command blocking, secret-input refusal, and 401/403 separation. The cockpit and assistant routes are still validated with fake HTTP responses; live VST compatibility, full signed Windows host lifecycle, trusted-publisher acceptance and physical-PC testing remain pending.


## Windows host operation lock and monotonic checkpoint boundary — 2026-11-13

The Windows host acquires a private per-installation `host.lock` before opening the SQLite database and holds it until shutdown. PR #85 adds an in-process asynchronous exclusive-operation provider shared by `SqliteOfficeIncidentStore` writes and `SqliteMonotonicCheckpointJournal` operations. This prevents an incident append/update from interleaving with a checkpoint coordinator operation inside the supported host process.

The process lock is atomic file creation with an owner PID and random ownership token. Release removes the lock only when the stored PID/token still match. A live owner blocks a second host; an unreadable or indeterminate owner fails closed. A child-process test exercises this boundary on CI runners.

This is not a general-purpose filesystem lock for arbitrary programs that bypass the Office Kit host and open the SQLite file directly. The private data directory ACL and single-host architecture define the supported writer boundary. Other platform hosts must supply their own equivalent cross-process serialization before enabling monotonic checkpoint coordination.

The checkpoint adapter remains metadata-only after PR #84. No TPM provider, external rollback-resistant anchor, incident-event/MAC atomic integration, power-loss proof or physical-machine validation is claimed.


## Windows host lock: stale-owner recovery

The Windows host acquires host.lock before opening its private SQLite database and holds it until shutdown. A lock record contains the owner PID and a random ownership token; release removes the file only if both still match. Stale-owner reclamation is serialized by an exclusive sibling file named host.lock.recovery. The contender re-reads the original lock and probes the owner again while holding that recovery gate before removing anything. A second stale-lock reclaimer fails closed while the gate exists, so it cannot delete a replacement host lock based on an earlier read.

The recovery gate is deliberately not auto-stolen. If the process crashes while holding it, startup reports windows_host_lock_recovery_in_progress. An operator must first verify that no Office Kit host or recovery process is active, inspect both lock records, and only then remove the stale recovery file. This favors single-writer safety over automatic recovery from an ambiguous recovery-gate crash. The lock still does not exclude arbitrary processes that bypass the supported host and open SQLite directly.

## Incident append bound to monotonic checkpoint — PR #86 (2026-11-13)

The generic SQLite checkpoint journal accepts an optional synchronous prepared-payload applier. For the incident append payload kind `office-kit.monotonic-incident-append.v1`, the coordinator follows this sequence:

1. Under the shared host operation lock, read the current checkpoint and construct a canonical incident snapshot/event, SHA-256 event hash, key ID, previous HMAC and event HMAC.
2. Persist a prepare record containing expected/next checkpoint and the bounded payload in SQLite.
3. Advance the external monotonic anchor using compare-and-advance.
4. In one SQLite `BEGIN IMMEDIATE` finalization transaction, revalidate the persisted payload, insert the incident snapshot, append-only event and HMAC, update the event-chain head, update checkpoint metadata and remove the prepare record.

Recovery distinguishes three states: anchor at the successor means finalize; anchor at the predecessor means discard the uncommitted prepare; an indeterminate or mismatched anchor means retain the prepare and fail closed. The finalization applier must be synchronous because it executes inside the SQLite transaction. An exception rolls back the event, HMAC, chain-head and checkpoint changes together.

When the incident-payload applier is configured (as in the Windows host composition), a checkpoint sequence advance requires the recognized incident-append payload. Finalization repeats this check against the persisted prepare row, so changing the payload to `null` after prepare cannot silently advance the checkpoint without appending the event. A generic journal without an applier retains its metadata-only checkpoint contract and must not be treated as an incident anchor. Event JSON, installation scope, sequence, previous hash, event hash, key ID, previous MAC and HMAC are revalidated before insertion.



The generic `MonotonicIncidentWriter` provides append/update methods that prepare their event payload under the coordinator lock and confirm the final checkpoint before returning. Update payloads bind the predecessor revision and snapshot digest. The journal accepts only recognized append/update payloads and applies either synchronously in the finalization transaction. PR #90 installed this writer as the Windows host's only public incident mutation path and was squash-merged as `009766a1aac5c237dc0720294c43c6aa18141f84`; its final PR HEAD `f8771a29b9873e0e61b3701dd5931787abd52e4c` passed CI `43599933818` and visual `43599933838`, with post-merge CI `43600154571` and visual `43600154514` also passing on main. PR #91 added process-termination recovery tests and was squash-merged as `419b45d4294509f1147b2d17375147cd15d1c0c9`; final PR HEAD `16256d4d6c01b0f652dd9694405a2d2cac23e944` passed CI `43601453827` and visual `43601453873`, with post-merge CI `43601790771` and visual `43601790788` passing on the merge commit. The returned facade does not expose the raw store or checkpoint journal, and Office Health uses the same facade.

**Current implementation boundary:** PR #90 routes the public Windows host `incidentStore.append()` and `update()` methods through `MonotonicIncidentWriter`; the raw store/checkpoint journal are not exposed by the host. PR #91 proves the two process-crash recovery branches with real SQLite/WAL and a test-only file-backed fake anchor. The default anchor provider still reports `unsupported`, so writes fail closed until a trusted platform provider exists; there is no unanchored fallback. Startup rejects a protected checkpoint that does not match the SQLite event-chain sequence and hash. The native TPM provider, power-loss proof and physical validation remain outstanding.

Tests use real temporary SQLite databases with WAL, `synchronous=FULL`, `BEGIN IMMEDIATE` and close/reopen recovery. Their monotonic anchor is a test-only fake whose capabilities are fixtures, not hardware evidence. No TPM, external rollback resistance, power-loss proof or physical-PC validation is claimed. The feature is a transaction/recovery primitive, not a production anti-rollback guarantee.

## 2026-11-14 — public host mutation policy

The Windows host has a single incident mutation facade integrated by PR #90. Diagnostics use that facade; callers cannot reach raw `prepareMonotonicAppend`, `applyPreparedMonotonicPayload`, or the low-level checkpoint journal through the returned host. PR #91 adds process-kill tests for termination after durable prepare/before anchor advance and after anchor advance/before SQLite finalization. Those tests use real SQLite/WAL and a test-only file-backed fake anchor; they are not TPM or power-loss evidence. If a trusted monotonic anchor is unavailable, writes are rejected rather than silently falling back to an unanchored chain. The default remains unsupported because no native TPM 2.0 provider is implemented.


The Windows host serializes owner-consented journal MAC-key rotation with the monotonic checkpoint journal lock. This prevents the active MAC provider from switching while an append/update payload is being prepared or finalized. The public facade exposes no direct store mutation methods; when the provider is unsupported, writes remain disabled.


## 2026-11-14 — monotonic writer process boundary

The supported Windows host opens its private SQLite database only after acquiring the per-installation singleton process lock and holds that lock until shutdown. Inside that single host process, the same asynchronous exclusive-operation provider serializes incident-store writes, checkpoint prepare/finalize/recovery and journal MAC-key rotation. The process lock is the cross-process boundary; the in-process provider is not itself a cross-process lock.

The host-contention integration test starts an actual writer process against a real SQLite/WAL file, then starts a second process that attempts the same host lock. The second process must fail closed with `windows_host_already_running`; after the first exits, the test reopens SQLite and verifies the incident event and monotonic checkpoint agree. The test anchor is an in-memory fake and does not establish TPM, power-loss or physical-machine guarantees. Programs that bypass the host and open the SQLite file directly remain outside the supported writer boundary. PR #93 final test HEAD `782b587b4e26898400b44473dd53b64423416066` passed Linux/Windows Node 22 and Node 26.13.1 CI run `43603350677` and Chromium visual run `43603350684` on the same SHA.


## Windows incident journal operating modes — 2026-11-15

The Windows host distinguishes authenticated journal integrity from external rollback protection.

- `authenticated_only` is allowed only for an installation that has never been enrolled with a monotonic anchor, when the provider explicitly reports `unsupported`, no prepared checkpoint exists, local checkpoint generation is zero, and the SQLite SHA-256 + keystore-HMAC chain verifies.
- In `authenticated_only`, the public incident facade writes directly through the authenticated SQLite incident store. The host reports `rollbackProtection=unsupported` and `hardwareBacked=false`. This is not a monotonic commit and must not be described as anti-rollback.
- Once a valid `protected` state has been observed, the host persists `monotonic-anchor-enrolled=true` in the installation-scoped CNG vault. If that marker exists but the anchor later becomes unavailable, the host reports `recovery_required` and blocks append/update. It must never downgrade the installation to `authenticated_only`.
- `unprovisioned`, `unavailable`, `mismatch`, `recovery_required`, corrupt enrollment markers, pending prepares and nonzero local generations without a matching protected anchor remain write-blocked.
- The default Windows monotonic provider is still `unsupported`; no production TPM 2.0 provider is implemented. CNG Software KSP protects the MAC key but is not a monotonic counter.
- HMAC detects database-only changes while the original CNG-protected key remains available. It cannot detect restoration or truncation to an older internally valid SQLite backup.

PR #95 implemented these mode boundaries and was squash-merged as `68be0150c8f5ecd5a59f28a99426110c0c9fed08` from PR HEAD `514736e844a51da0d3b3e74f0485e6b535d14eb1`. CI `43710997821` and Chromium visual regression `43710997810` passed on that same SHA. The authenticated-only-specific test uses real temporary SQLite/WAL with a fake secret vault and unsupported anchor; it is not TPM or native CNG evidence. Separate Windows CI native CNG integration steps passed in the same workflow.

This section supersedes earlier blanket statements that every incident write must fail whenever the monotonic provider is unsupported. The correct rule is: allow authenticated-only writes solely for a fresh never-protected installation under the exact conditions above; keep protected or ambiguous installations fail-closed.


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
## Windows TPM capability discovery boundary — 2026-11-17

The Windows CNG helper exposes `tpm-capabilities` as a read-only diagnostic. It first checks TPM 2.0 metadata, creates a TBS context only for a supported TPM 2.0 device, and submits `TPM2_GetCapability(TPM_CAP_COMMANDS)`. It never submits an NV mutation command.

The capability response is advisory only. Firmware advertisement is not equivalent to TBS allow-list permission, usable NV authorization, persistent index identity, or atomic compare-and-advance. The returned result must keep `tbsCommandPermissionVerified=false`, `nvProvisioningPerformed=false`, `monotonicAnchorAvailable=false` and `protectionPromotionAllowed=false`.

The follow-up parser hardening requires `TPM_ST_NO_SESSIONS` because the request contains no authorization sessions. It validates the declared response size, success code, `moreData` byte, capability selector, bounded count, exact payload length and uniqueness of command codes. If `moreData` is true, a missing code is unknown rather than a confirmed negative. These checks prevent malformed or differently framed responses from being interpreted as a valid command list.

This component is discovery-only. It is not a monotonic anchor provider and does not change incident-journal protection mode.

## Validation and packaging follow-up — 2026-11-17

PR #103's strict TPM response parser and synthetic protocol harness were squash-merged as `51d5db49309e02f2e42594194ab778651e26d2ae` from final PR HEAD `dd6e74faf7d66b3f6459a397f3357b2bf759e5eb`; CI `44095809628` and Chromium visual `44095809554` passed on that same SHA. The harness validates parser framing only; it does not emulate TPM authorization, TBS allow-list policy or hardware counter behavior.

A separate distribution gap is tracked by [issue #104](https://github.com/AndreVazao/office-kit/issues/104): the current portable Windows host bundle is Universal-only. The three edition source allowlists are built independently, but DGM-MAT and VST do not yet have their own installable desktop bundles/installers. Future packaging must preserve the existing adapter and credential isolation.

The PR #103 squash merge commit `51d5db49309e02f2e42594194ab778651e26d2ae` passed post-merge CI `44096288229` and visual regression `44096287944` on the same main SHA. Windows CI executed the deterministic parser harness, native CNG integration and portable bundle E2E. No physical TPM provisioning or TPM-backed rollback test was performed.


## 2026-11-17 — edition-specific Windows launch and bundle boundary

DGM-MAT and VST have separate Windows CLI entrypoints and persistent roots (`%LOCALAPPDATA%\\OfficeKit\\DGM-MAT` and `%LOCALAPPDATA%\\OfficeKit\\VST`). Each composition imports only its own adapter/session or token provider. Universal retains its existing generic launcher and data root.

The portable DGM-MAT/VST bundle builder derives files from the corresponding source-package allowlist instead of copying a hand-maintained cross-edition tree. Each bundle manifest declares its edition, adapter allowlist, excluded adapter, CLI entrypoint, runtime and safe defaults. The test gate compares the actual files with that manifest and exercises the shipped launcher with an empty temporary profile. A CI-only self-signed publisher is trusted only during the disposable test and removed afterward; this is not commercial publisher signing.

All editions start disconnected. DGM-MAT bootstrap credentials and VST observer tokens are not accepted on command lines or JSON control messages; provisioning remains an explicit owner-consented host API operation. The adapters expose read-only state only. Portable bundles do not provide installer lifecycle, upgrade/rollback/uninstall, live backend validation or physical-machine installation evidence.


## 2026-11-21 — Exact-head validation checkpoint — Windows publisher trust boundary

PR #107's portable Universal/DGM-MAT/VST bundles passed GitHub-hosted Windows Node 22 and Node 26.13.1 smoke tests at HEAD 655c8f5c2cc7651473ca3e78327cb5d5d5512e73 (CI run 44889811486); browser visual regression also passed at that same HEAD (run 44889811413).

This does not close the Windows publisher trust boundary. PR #107's WinVerifyTrust rewrite was reverted in commit f26f4b365a9ae48cca67bd1c2504ab4404d3846f to the bounded PowerShell Get-AuthenticodeSignature implementation. The 2026-11-22 follow-up removes the process-environment SHA-1 pin from the production host and portable edition launchers. Until an installer-authenticated publisher policy is provisioned, the default host verifier now fails closed with `windows_host_publisher_policy_unavailable` before opening SQLite. The explicit thumbprint parameter remains for isolated tests only; it is not exposed through the production CLI. The PowerShell child process remains bounded by the 15-second runChecked timeout. This is an intentional startup gate, not completion of publisher trust.

docs/security/WINDOWS_AUTHENTICODE_POLICY.md is a normative design contract only. Production acceptance still requires installer-provisioned authenticated publisher policy, SHA-256 SPKI pinning, exact signature-index/signer binding, separate install/update and offline-startup revocation policies, bounded non-interactive verification, and native Windows tests for valid, untrusted, expired, revoked/unknown, tampered, wrong-publisher and multi-signature cases. The implementation must fail closed when policy or revocation evidence is unavailable.

PR #107 was squash-merged on 2026-11-21 as `b27136a974d25bb1f3572a5bdb8700f359ac2627` from final PR HEAD `75fd8d027d69d49fc11c0b20f7e1d58d5eece0e4`. CI run [44911614409](https://github.com/AndreVazao/office-kit/actions/runs/44911614409) passed Linux and Windows on Node 22 and Node 26.13.1, including the Universal, DGM-MAT and VST portable bundle E2E steps. Visual regression [44911614342](https://github.com/AndreVazao/office-kit/actions/runs/44911614342) passed on that same final PR HEAD.

The merge delivers portable Windows bundles only. It does not close issue #110 or establish commercial publisher trust; MSI/MSIX installers, signed commercial distribution, live backend integration and physical-PC installation remain unvalidated.


## 2026-11-21 — SQLite finalization process-crash boundary

PR #111 was squash-merged as `b8cff02dd9f74886df6c39895213cc03e31a4bbf` from final PR HEAD `362ac780cb7f9c31b7111ac6b7384a2179357abb`. CI [44912644014](https://github.com/AndreVazao/office-kit/actions/runs/44912644014) passed Linux and Windows on Node 22 and Node 26.13.1; the new subtest was observed passing in all four job logs. Browser visual regression [44912644019](https://github.com/AndreVazao/office-kit/actions/runs/44912644019) passed on that exact PR HEAD. Post-merge CI [44913217716](https://github.com/AndreVazao/office-kit/actions/runs/44913217716) and visual regression [44913217681](https://github.com/AndreVazao/office-kit/actions/runs/44913217681) also passed on the merge commit.

The test uses a real child process and a real SQLite file configured with WAL, `synchronous=FULL` and immediate transactions. It terminates the child after the incident payload has been applied inside the finalization transaction but before checkpoint update and prepare deletion. Reopening the database confirms that the interrupted transaction rolled back atomically, the durable prepare remains, and recovery finalizes the event exactly once. The monotonic anchor is an explicitly test-only file-backed fake. This is process-termination evidence, not TPM, hardware rollback resistance, power-loss durability or physical-PC validation.


## 2026-11-21 — lifecycle store installation partition binding

PR #113 was squash-merged as `e4800a76747f84b35e0f14fa4babf071c2d30de2` from final PR HEAD `6c2295d569ed8b64170dcd3dcb641987b0399445`. On the exact PR HEAD, CI [44914347607](https://github.com/AndreVazao/office-kit/actions/runs/44914347607) passed Linux and Windows on Node 22 and Node 26.13.1; the two new partition-binding regressions were observed passing in all four job logs. Visual regression [44914336936](https://github.com/AndreVazao/office-kit/actions/runs/44914336936) passed on that same HEAD. Post-merge main CI [44914574477](https://github.com/AndreVazao/office-kit/actions/runs/44914574477) passed all four jobs and visual regression [44914574487](https://github.com/AndreVazao/office-kit/actions/runs/44914574487) passed on the merge commit.

The store now rejects a record whose `installationId` differs from its SQLite partition on both save and load. This prevents a mismatched persisted JSON record from making the lifecycle controller pass another installation ID to the injected driver. The new store regression uses a real `node:sqlite` connection with an in-memory test database. The separate host-composition test persists through the host's real SQLite file across close/reopen, but its OS/package driver remains injected/fake. This is a partition-consistency fix, not authenticated-record tamper protection, an MSI/MSIX installer, a native Windows service driver or physical-PC validation.


## License activation — same-host SQLite seat boundary (2026-11-21)

The generic `LicenseActivationRegistry` enforces `maxInstallations` inside the store's per-license atomic transaction. PR #115 adds a real integration test in which two separate Node.js processes share one on-disk SQLite/WAL database, both reach the transaction boundary while a parent holds `BEGIN IMMEDIATE`, and then race for a single seat. Exactly one activation commits; the other observes the committed state and is rejected. A fresh database connection confirms one active installation.

This is evidence for same-host multi-process serialization on a local filesystem. The test verifier is a deterministic fake; the result does not establish a production issuer keyring, signed-license authenticity, cross-PC/offline coordination, network-share locking, power-loss durability or physical-host behavior. Native host integration and production key management remain separate release gates. CI [44916584036](https://github.com/AndreVazao/office-kit/actions/runs/44916584036) and visual [44916584062](https://github.com/AndreVazao/office-kit/actions/runs/44916584062) passed on PR HEAD `0b4bbcf12716ef856f1c66e89ebdd9a07de5f590`.


## 2026-11-22 — Remove environment-controlled publisher pin from production startup

A follow-up change removes `OFFICE_KIT_CNG_SIGNER_THUMBPRINT` as an implicit input to `verifyAuthenticodeHelper` and removes the corresponding environment-variable prerequisite from the DGM-MAT/VST portable launcher. The default `createWindowsHost` verifier supplies no publisher identity, so it fails closed with `windows_host_publisher_policy_unavailable` before SQLite is opened. An explicit thumbprint remains available only to isolated tests of the PowerShell verifier. Test harnesses may still set the environment variable for their separate injected verifier; that value is not consumed by the production host. This does not yet implement installer-authenticated SHA-256 SPKI policy, signature-index binding or revocation policy. The change remains subject to Windows/Linux CI and visual regression on its final PR HEAD.

## VST public health, private authentication and remote transport — 2026-11-23

PR #132 is integrated as `2dcfcb6d892ebdcf454855d736a3dc086df31869` from final PR HEAD `793c11fbd5ad8cf7992aff855ae40b62ab20a869`. CI [45207975655](https://github.com/AndreVazao/office-kit/actions/runs/45207975655) and visual regression [45207975761](https://github.com/AndreVazao/office-kit/actions/runs/45207975761) passed on that exact PR HEAD.

The adapter now declares explicit, frozen public/private path lists:
- `GET /health` is the only public cockpit health route. It receives no `X-Token`, does not consult the private token provider and cannot set or clear `authenticationRejected`.
- `GET /observer/summary` and all other private cockpit routes continue to use the owner-approved in-memory session token and backend scope enforcement.
- A public 401/403/5xx/timeout is recorded as a health-section failure only. Private endpoint authentication rejection remains fail-closed.
- Adapter tests cover public 401, 403, 503 and timeout, subsequent private observer reads, path classification and immutability. Host and session integration tests verify that public health omits the token while private reads retain it.
- Issue #129 is closed. This is adapter/unit/host integration evidence on GitHub runners, not a live VST backend or physical-PC E2E.

PAPER control remains disabled. Issue #121 documents that the backend must atomically guarantee PAPER mode for every control operation, reject REAL/UNKNOWN/SAFE_MODE states and return authoritative post-operation state before Office Kit can expose those controls.

Remote VST connectivity remains disabled; the adapter still accepts only exact loopback `http://127.0.0.1:8765`. Issue #124 tracks a future private Tailscale Serve HTTPS path using a VST-issued paired-device token, server-side owner/device/scope/revocation checks and verified ingress identity. Do not trust client-supplied Tailscale identity headers, send owner tokens over raw LAN HTTP, allow arbitrary remote URLs or expose the VST listener publicly. Physical Windows-PC and Android E2E over the actual tailnet are required before remote readiness is claimed.


## 2026-11-24 — Windows publisher-policy trust and freshness boundaries

The Windows host now has a native WinTrust implementation on the PR #139 branch. It explicitly verifies primary signature index 0, extracts the signer certificate from the same WinTrust provider state, compares the signer SPKI SHA-256 with the signed policy and applies distinct online-install/update and cache-only-runtime revocation modes. Missing policy and verification failures remain fail-closed before SQLite is opened.

This is not yet a complete trust chain:

1. **System executable root:** the shared resolver uses absolute paths and sanitizes child PATH/PSModulePath, but currently derives the Windows root from inherited `SystemRoot`/`WINDIR`. A hostile parent can supply a forged but internally consistent local root. The installer/launcher must establish the root through a trusted OS boundary; no PATH fallback is acceptable.
2. **Policy freshness:** the signed `publisher-policy.json` currently resides in the per-user data root. A valid signature proves authorization, not freshness. A user able to restore an older signed envelope can replay an old publisher pin unless the host compares it with a protected monotonic high-water mark outside that user-writable root.
3. **Update transaction:** policy envelope and protected version/hash anchor must be committed atomically or through a crash-recoverable two-phase protocol. Missing, cleared or inconsistent anchor state must fail closed or enter explicit recovery; it must never silently recreate trust state.
4. **Installer authority:** the elevated installer/update path must verify its own signed package before provisioning the installation-scoped CNG key and policy envelope. Ordinary startup must not regenerate an existing key or silently provision trust.
5. **Evidence:** unit/fake policy tests, GitHub-hosted native Windows tests and physical installation are separate evidence classes. Do not infer commercial publisher trust, TPM anti-rollback or physical-PC acceptance from CI.

Issues #140 and #141 track the system-root and policy-replay gaps. Issue #110 remains the parent Windows production gate and #104 owns installer/update provisioning. The host remains fail-closed until these boundaries and the complete native test matrix are validated.


## 2026-11-25 — trusted package boundary before host bootstrap

The current Windows portable bundle is a development/test artifact, not an installer trust root. Its CMD launcher starts the bundled Node runtime directly. The build script discovers Node and the CNG helper through build-time environment/search mechanisms. The CNG helper is launched as a child of the Node host; it cannot authenticate its own earlier launch. Therefore, adding `GetSystemDirectoryW` only inside that helper would not close the pre-host binary-planting boundary.

The next architecture boundary must be an OS-verified package deployment or a separately authenticated native launcher. That boundary must establish package publisher identity and a trusted System32 directory before launching Node or any helper, then pass only a constrained, authenticated installation/edition/system-root handoff. No inherited environment value or user-controlled command-line argument may select the trust root.

MSIX is a candidate because package deployment validates the signed package and publisher chain, but it does not support drivers or per-user Windows services; it supports session-0 per-machine services under the supported system accounts. MSI is a candidate only when authored as a fully verified signed installation: signed package, complete cabinet coverage and package-contained/installed custom actions. Neither is selected until a real prototype proves the Office Kit host lifecycle and install/upgrade/rollback/repair/uninstall behavior on supported Windows versions.

The publisher-policy anti-replay anchor is a separate requirement. The current CNG Software KSP key and read-only TPM capability probe do not provide a monotonic TPM NV counter. Policy version/hash must be protected outside the user-writable profile and updated through a crash-recoverable transaction. Do not silently recreate a missing anchor or downgrade to user-writable SQLite.

PR #139 remains Draft. CI and visual regression passed on HEAD `13b190de4c4a0e18cb1ba33c9ad2d8e9344629fb` (CI [45405580412](https://github.com/AndreVazao/office-kit/actions/runs/45405580412), visual [45405580584](https://github.com/AndreVazao/office-kit/actions/runs/45405580584)); this does not close #104, #110, #140 or #141 and does not establish physical-PC acceptance.


## 2026-11-25 — exact CI evidence and package trust gate

The exact main SHA `027851c04ff1b23d239b90a06bfc4ef84aecf425` passed push CI [45221372710](https://github.com/AndreVazao/office-kit/actions/runs/45221372710) and visual regression [45221372578](https://github.com/AndreVazao/office-kit/actions/runs/45221372578). PR #139's previous documentation head `c64e45522b71cc5cc6bbcaa3d8dc4e270afa7899` passed all four CI matrix jobs [45624054630](https://github.com/AndreVazao/office-kit/actions/runs/45624054630) and visual [45624032952](https://github.com/AndreVazao/office-kit/actions/runs/45624032952). A new documentation commit creates a new head and requires fresh validation.

PR #108's current code head `0bae4e7b7095863efe04d5b76f480cdcf69603d2` passed CI [45564991138](https://github.com/AndreVazao/office-kit/actions/runs/45564991138) and visual [45564991305](https://github.com/AndreVazao/office-kit/actions/runs/45564991305), but the branch is 24 commits behind main and the real-browser/GLB acceptance remains open.

No installer format has been selected. MSIX and fully verified MSI remain candidates pending proof of Office Kit's host/service requirements, package-content signature coverage, first-install trust provisioning and full lifecycle on supported Windows versions. Issues #104, #110, #140 and #141 remain open; no production or physical-PC readiness is implied.


## 2026-11-26 — isolated Windows bootstrap probe and trust boundary

PR #139 adds `native/windows/OfficeKit.Bootstrapper/`, a .NET 8 diagnostic executable which obtains System32 using `GetSystemDirectoryW` and reads package identity using `GetCurrentPackageFullName`. Its Windows CI step builds and executes the probe with normal environment variables and with both inherited `SystemRoot` and `WINDIR` forged to the same decoy directory. The result remains the OS-reported system directory.

This proves only that the isolated probe does not derive its output from those environment variables on GitHub-hosted Windows runners. It does **not** prove MSIX activation, Package Integrity Enforcement, a signed bootstrapper, parent/child authentication, a constrained IPC handoff, or safe launch of Node. The production resolver `packages/windows-host/src/windows-system-executable.mjs` still derives its root from inherited environment values and is not yet connected to this probe. Issue #140 therefore remains open; do not describe binary planting as fixed.

The current PR #139 head `ed38174ffd182d305ddecc587fb2f813ecab19bb` passed CI [#45815953920](https://github.com/AndreVazao/office-kit/actions/runs/45815953920) in all four Linux/Windows Node 22/26.13.1 jobs and visual regression [#45815953932](https://github.com/AndreVazao/office-kit/actions/runs/45815953932) on the same SHA. The PR remains Draft. Issue #141 is still open: no protected policy-version/hash high-water mark or TPM NV anchor is implemented. Issues #104 and #110 remain the installer/publisher-policy production gates.

GitHub currently reports `main` as unprotected and required status-check enforcement disabled. Issue #142 tracks the branch-ruleset requirement. No repository settings were changed. Universal remains backend-neutral; DGM-MAT and VST retain edition-specific host/adapters and isolated data/credential boundaries.


## 2026-11-26 14:06 UTC — exact-head validation and repository governance

The current main SHA remains `027851c04ff1b23d239b90a06bfc4ef84aecf425`; its latest push CI [#45221372710](https://github.com/AndreVazao/office-kit/actions/runs/45221372710) and visual regression [#45221372578](https://github.com/AndreVazao/office-kit/actions/runs/45221372578) passed on that SHA.

The last code-changing checkpoint in PR #139, `26dcb98a2abbe2143615dd2182e4e71ea9903eb1`, passed CI [#45834056733](https://github.com/AndreVazao/office-kit/actions/runs/45834056733) in all four Ubuntu/Windows Node 22/26.13.1 jobs and visual regression [#45834056699](https://github.com/AndreVazao/office-kit/actions/runs/45834056699). The preceding Windows Node 22 timeout was a real failure; the test was moved out of aggregate-suite contention, retained as a dedicated native test, switched to an allowlisted absolute PowerShell path/sanitized environment and given a bounded 30-second timeout. The resulting documentation-only PR head must be checked separately.

The .NET 8 bootstrapper project calls `GetSystemDirectoryW` and `GetCurrentPackageFullName`, and its Windows CI probe is stable under forged matching `SystemRoot`/`WINDIR`. It remains a probe, not a signed MSIX entry point, authenticated launcher, Node handoff or IPC channel. The production resolver still trusts inherited environment values, so #140 remains open. No policy anti-replay high-water mark or TPM NV provider exists, so #141 remains open.

PR #108 remains isolated to `avatar-studio/`, exact HEAD `fc20d1dce8d3d6182906e7a0386255686a72b406`; CI [#45792318835](https://github.com/AndreVazao/office-kit/actions/runs/45792318835) and visual [#45792318876](https://github.com/AndreVazao/office-kit/actions/runs/45792318876) passed. Its branch is 225 commits ahead and 24 behind main. Browser acceptance and GLB inspection remain pending.

GitHub branch metadata reports `main.protected=false`; issue #142 tracks required PR and exact-head CI/visual enforcement. No repository settings were changed. Universal remains backend-neutral; DGM-MAT and VST retain isolated host compositions, adapters, credentials and data roots. Portable bundle CI does not establish installer, live backend, physical-PC or commercial readiness.


## 2026-11-27 — unsigned MSIX structural prototype and CI correction

PR #139 added an isolated MSIX packaging experiment under tools/windows/msix-prototype/. On the code checkpoint 2ead8f6a544303e5525bacbe37db5c4a23c38bf5, CI [#46008048821](https://github.com/AndreVazao/office-kit/actions/runs/46008048821) passed all four Ubuntu/Windows Node 22/26.13.1 jobs and visual regression [#46008048810](https://github.com/AndreVazao/office-kit/actions/runs/46008048810) passed on the same SHA. Both Windows jobs built the .NET probe, ran the forged-SystemRoot/WINDIR check, built and unpacked the unsigned MSIX, inspected the manifest/block map/executable, and completed the existing CNG/WinTrust and three portable edition bundle tests.

The MSIX output is deliberately unsigned and uses a development-only publisher. The bootstrapper executable is still a diagnostic probe: it reports GetSystemDirectoryW and package identity, then exits. It does not launch Node, authenticate a parent/child handoff, install/activate the package, demonstrate runtime PICE tamper blocking, or implement upgrade/rollback/repair/uninstall. Issues #104, #110, #140 and #141 remain open. No installer or production readiness is claimed.

The preceding exact head 868769e291613ac12c02c724779943ae11c946e8 had a real test failure: windows-service-inspection.test.mjs still expected 60 seconds to be rejected after the implementation raised its maximum to 90 seconds to accommodate the 60-second CIM operation timeout plus process overhead. The test was corrected on 2ead8f6 to reject values below 250 ms and above 90 seconds, and to accept/assert the 90-second upper boundary. No failing test was skipped or suppressed.

The MSIX prototype build is being hardened to refuse filesystem roots, the repository root, output paths containing the repository, reparse-point output directories and non-empty output directories. It no longer recursively deletes a caller-supplied output path. New Windows CI tests verify that a sentinel file in a non-empty output directory remains unchanged. This additional guard is awaiting validation on the next exact PR head.

### Experimental MSIX activation boundary — 2026-11-28

The Windows bootstrap probe now has a CI-only signed-package activation path. The test signs the prototype with an ephemeral self-signed certificate, installs it through the Windows package deployment API, activates the declared application through the Shell AppsFolder identity, and verifies package full/family identity from inside the packaged process. The process calls GetSystemDirectoryW and writes a diagnostic marker into its package LocalState directory; CI compares the reported system directory with the runner's actual System32 path. The installed manifest is inspected for the Package Integrity Enforcement declaration.

This experiment establishes that the prototype can be signed, installed and Shell-activated on the hosted Windows CI image. It does not establish a production trust root: the certificate is test-only, the probe does not launch Node, no parent/child or IPC handoff is authenticated, runtime package tamper blocking is not tested, and no production CNG policy is provisioned. Do not treat package identity or the LocalState marker as a security capability or authorization token. A production host must still validate its own trusted package/launcher boundary and reject forged environment-derived system paths.

The exact code checkpoint dc8c202e89db51be93fe51b319bcd60c6d92bbc8 passed CI 46150519236 and visual regression 46150519209. Later README and architecture documentation commits require fresh checks on their resulting exact HEAD.


## Exact-head evidence refresh — 2026-11-29

Code/test evidence checkpoint (before this documentation-only refresh): `99535de77c77356bcb1b92c54bc90ea2b67b079a`. The six documentation updates below are later commits and require fresh exact-head CI and visual validation.

- Office Kit CI [#46156068893](https://github.com/AndreVazao/office-kit/actions/runs/46156068893): all four Ubuntu/Windows Node 22/26.13.1 matrix jobs passed. Both Windows jobs passed the MSIX output-directory safety checks, unsigned package build/unpack, ephemeral-certificate package signing/install/Shell activation, installed PICE process-trust-label inspection, write-handle denial check, native WinTrust/CNG tests and the Universal/DGM-MAT/VST portable bundle E2E tests.
- Visual regression [#46156068879](https://github.com/AndreVazao/office-kit/actions/runs/46156068879): passed on the same exact HEAD.
- The installed-package test reports `processTrustLabelAceVerified=true` and `packageExecutableWriteAccessDenied=true`. It deliberately reports `runtimeTamperBlockingVerified=false`: no offline/privileged package modification or Windows repair/remediation was simulated.
- The MSIX entry point remains a diagnostic probe. It does not launch Node, authenticate a host process, or establish parent/child IPC. The production SystemRoot resolver still consumes inherited SystemRoot/WINDIR; a matching forged pair can still select a decoy root. Issue #140 remains open.
- No protected monotonic publisher-policy high-water mark exists; the default anchor remains unsupported/fail-closed. Issue #141 remains open.

These checks apply only to this exact GitHub-hosted CI HEAD. They do not establish commercial publisher trust, physical-PC acceptance, production installer/update/repair/uninstall, runtime PICE tamper remediation, authenticated host handoff, or anti-replay. Keep PR #139 Draft and do not merge on this evidence alone.

## 2026-11-29 — MSIX activation and trust-boundary evidence

The isolated MSIX experiment now signs the prototype package with an ephemeral self-signed CI certificate, installs it through Windows package deployment, and activates the declared app through the Shell AppsFolder identity. The packaged process reports package full/family identity, its image path and package path using Windows APIs. The test verifies the installed manifest's PICE declaration, a Process Trust Label ACE on the package directory, and that the ordinary CI process cannot acquire a write handle to the installed bootstrapper executable. The package and temporary trust certificate are removed in the test cleanup.

This is a real Windows package deployment/activation test on disposable GitHub-hosted runners. The ACL and write-handle checks do not prove privileged/offline tamper resistance, runtime PICE enforcement/remediation, or commercial publisher trust. The certificate is test-only. The probe exits after diagnostics; it does not launch Node, authenticate a child process or expose a production IPC capability. Package LocalState markers are test evidence only, never credentials or authorization tokens.

PR #139 exact HEAD `f4714d1be24a2bf133f8c798cf9c61e3d07143ea` passed CI [#46257920993](https://github.com/AndreVazao/office-kit/actions/runs/46257920993) and visual regression [#46257920981](https://github.com/AndreVazao/office-kit/actions/runs/46257920981) on the same SHA. The production SystemRoot provenance gap (#140), publisher-policy anti-replay gap (#141), signed installer lifecycle (#104/#110), and physical-PC acceptance remain open.

## 2026-11-29 — real MSIX activation test failure and correction

The documentation-updated checkpoint `15a6864f241140f5e0fbde6e73438b6af30ddc79` exposed a real Windows Node 26.13.1 failure in the signed MSIX activation integration step. CI [#46269700260](https://github.com/AndreVazao/office-kit/actions/runs/46269700260) failed only in the Windows Node 26.13.1 job; Ubuntu Node 22/26 and Windows Node 22 passed. Visual regression [#46269700240](https://github.com/AndreVazao/office-kit/actions/runs/46269700240) passed on the same failing code/documentation HEAD.

The failing PowerShell assertion reported that the activation marker object had no `ok` property. The test did not treat the marker as valid and the workflow remained red. The correction on code checkpoint `5acd9586d0329d030edf5c100f7d0795f1f5ef39` serializes the diagnostic result once while its compile-time anonymous type is available, writes that exact UTF-8 JSON string to both stdout and the package LocalState marker, and validates that the marker is a non-empty JSON object with the required `ok` and `probeOnly` fields before reading it. This preserves the integration assertion; it does not skip, fake or weaken it.

Fresh CI and visual regression are required on the documentation-updated head created after this correction. The runs associated with `5acd958` are separate from the earlier failed run and must not be conflated. The MSIX experiment remains test-only: ephemeral self-signed publisher, hosted Windows runners, no Node launch, no authenticated IPC, no commercial trust, no privileged/runtime tamper-remediation proof and no physical-PC acceptance. Issues #104, #110, #140 and #141 remain open. PR #139 stays Draft.


## 2026-11-29 — Windows bootstrap-to-host trust contract

The isolated bootstrapper now has a companion design contract at `native/windows/OfficeKit.Bootstrapper/HANDOFF_PROTOCOL.md`. It does not authorize a launcher implementation yet. A private inherited pipe is treated as transport only, not identity. The receiving host must prove the actual creating process and its package family/image identity independently; PID, pipe name, command line, environment, same-user ACL and a self-reported JSON frame are not accepted as authentication. The frame, after peer verification, is one-shot, versioned, bounded to 16 KiB, installation/edition-bound, and carries no arbitrary arguments or environment overrides.

The current MSIX probe remains diagnostic-only and does not launch Node. The production resolver still trusts inherited `SystemRoot`/`WINDIR`; issue #140 remains open. Installer policy provisioning (#104), commercial Authenticode validation (#110), and protected anti-replay (#141) remain separate gates. Universal remains backend-neutral; DGM-MAT and VST adapters remain separate, with no backend modifications.


## 2026-11-29 — Windows process identity API research

The bootstrapper research now includes `native/windows/OfficeKit.Bootstrapper/PROCESS_IDENTITY_API_RESEARCH.md`, which inventories documented APIs to query a process image, package family/full name, PID and creation time through a process handle, and to constrain inherited handles with STARTUPINFOEX/HANDLE_LIST. These APIs establish useful process facts but do not, on their own, prove the actual creator relationship. A parent-process attribute, PID, private inherited pipe or same-user ACL cannot be accepted as sole authentication.

This remains a research checkpoint. The MSIX executable remains diagnostic-only and does not launch Node. The production resolver still consumes inherited `SystemRoot`/`WINDIR`; issue #140 remains open. Do not proceed to host launch until an isolated adversarial harness proves the complete peer relationship or the design is rejected.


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


## 2026-12-14 — Superseding repository checkpoint: Avatar Studio integrated; project persistence CI automated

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
