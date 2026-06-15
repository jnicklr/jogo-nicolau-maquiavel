# CHANGELOG — O Príncipe de Valdorno

> **Contexto para a próxima sessão.** Este arquivo registra tudo que foi implementado
> até agora. Leia-o antes de continuar o desenvolvimento.

Jogo 3D narrativo e estratégico em Unity inspirado em *O Príncipe* de Maquiavel: o
jogador é a nova Alteza do Principado de Valdorno e toma decisões políticas que alteram
8 variáveis do reino (Lealdade, Apoio Político, Apoio Popular, Medo, Reputação, Riqueza,
Força Militar, Estabilidade — escala 0–100), ao longo de 3 dias, culminando em 1 de 10 finais.

**Regra de ouro do projeto:** a cena `Assets/Scenes/ThroneRoom.unity` e todos os assets de
`Assets/Data/` são **gerados pelo menu `Tools > Build Throne Room`** (editor script).
Nunca editar a cena YAML à mão — qualquer mudança de cena/conteúdo se faz nos builders em
`Assets/Scripts/Editor/` e roda-se o menu de novo (idempotente).

---

## Fase 1 — MVP da Sala do Trono (2026-06-10)

Primeira versão jogável: sala do trono, mensageira Isabetta entra pela porta, caminha até
o trono, notificação "Clique no mensageiro para conversar", clique → transição suave de
câmera → diálogo RPG com typewriter → evento **EVT_001 "Protesto nos Portões"** com 4
escolhas → deltas aplicados às variáveis → consequência narrativa.

**Implementado:**
- 21 scripts C# em `Assets/Scripts/` (namespaces `ThePrince.*`): estado do reino
  (`KingdomStateManager`, fonte única da verdade, clamp 0–100, evento `VariableChanged`),
  diálogo (`DialogueManager`/`DialoguePanelUI`), escolhas (`DecisionManager`/`ChoicePanelUI`),
  eventos via ScriptableObject (`EventDefinitionSO` + `DecisionChoice` + `EventManager`),
  NPC, câmera por lerp entre anchors, UI completa (notificação, consequência, painel de variáveis).
- Editor builder com `[MenuItem("Tools/Build Throne Room")]` que monta a cena inteira
  programaticamente (sala com prefabs do Modular Castle, trono FBX normalizado p/ ~2,2 m,
  Canvas UI, wiring de todos os `SerializeField`).

**Decisões técnicas (continuam valendo):**
- Prefabs do Modular Castle estão em **serialização binária** (era Unity 5) → impossível
  ler pivôs/fileIDs; o builder **mede `Renderer.bounds`** em build time para posicionar tudo.
- TMP Essentials ausente no projeto → o builder importa na 1ª execução e pede para rodar
  o menu de novo (comportamento esperado).
- Sem pacotes novos: Built-in RP, Input Manager **legado**, sem Cinemachine/NavMesh/Input System.
- Código em inglês, conteúdo narrativo em português (convenção dos docs de pré-produção).
- Deltas do EVT_001 seguem o pedido do usuário (divergem levemente de
  `docs/pre-producao/07_EVENTOS_JOGAVEIS.md`).

**Testado pelo usuário no Unity: funcionou** (o jogo terminava após o EVT_001 — limite do MVP).

---

## Fase 2 — Castelo explorável, ciclo de dias e banco de dados completo (2026-06-11)

Transformação em jogo completo, conforme pedido do usuário (perspectiva: **1ª pessoa**;
campanha: **3 dias × 4 audiências** — escolhas dele via AskUserQuestion).

### Loop de jogo
1. **Dia 1**: intro cinematográfica (câmera aberta, Isabetta + EVT_001, clique no mensageiro).
   Ao terminar, o jogador ganha controle 1ª pessoa (WASD + mouse, **E** para interagir).
2. **4 audiências/dia**: NPC (cápsula colorida por personagem) entra pela porta, espera diante
   do trono; jogador se aproxima e interage → câmera cinematográfica → diálogo → 4 escolhas →
   consequência → NPC sai → próximo.
3. **Castelo expandido**: porta na parede leste do salão → corredor → **quarto** (norte, cama)
   e **sala de planejamento** (sul, mesa com mapa). O painel de variáveis **não é mais fixo**
   — só aparece interagindo com a mesa.
4. Após a 4ª audiência, a cama libera **Dormir** → `DaySummaryUI` (consequências do dia +
   deltas líquidos) → Continuar → próximo dia (acorda no quarto), **ou** tela de final.
5. Finais: derrota imediata (Estabilidade = 0, após qualquer escolha), derrotas de checkpoint
   (avaliadas ao dormir), finais de campanha após o dia 3 (sempre há um, via fallback).
   `EndingUI` com "Jogar novamente" (recarrega a cena).

### Banco de dados (gerado em `Assets/Data/` por `CampaignDatabaseBuilder`)
- **6 personagens** (`Characters/`): Isabetta (mensageira), Vittore (general), Ruggiero (nobre),
  Marta (porta-voz do povo), Caterina (embaixadora do Ducado de Morvano), Cesare (conselheiro).
- **16 eventos** (`Events/`), 3–4 escolhas cada com deltas e consequências em PT:
  - Dia 1 "O Primeiro Teste": EVT_001 Protesto nos Portões, EVT_002 O Soldo Atrasado,
    EVT_003 O Banquete dos Nobres, EVT_004 O Grão Desaparecido.
  - Dia 2 "A Corda Esticada": EVT_005 A Carta do Ducado, EVT_006 Rumor de Conspiração,
    EVT_007 O Julgamento do Capitão, EVT_008 O Dízimo do Templo.
  - Dia 3 "O Preço da Coroa": EVT_009 O Ultimato do Ducado, EVT_010 A Marcha da Fome,
    EVT_011 O Preço da Lealdade, EVT_012 A Hora do Decreto (4 filosofias de governo).
  - **4 variantes condicionais** que substituem o evento do slot: EVT_V01 Sussurros de Medo
    (Medo ≥ 60), EVT_V02 Cofres Vazios (Riqueza ≤ 25), EVT_V03 Generais Inquietos
    (Lealdade ≤ 30), EVT_V04 O Favorito do Povo (Apoio Popular ≥ 70).
- **10 finais** (`Endings/`): Colapso do Estado (imediato), Golpe no Escuro, A Praça em
  Chamas, Tirano Sem Trono, Coroa de Dívidas (checkpoints), O Príncipe de Maquiavel
  (especial), O Bem-Amado, A Paz do Medo, O Equilibrista, Um Trono de Vidro (fallback).
- **3 dias** (`Days/`) + **`Campaign.asset`** (dias + finais).
- Lore completa + tabelas de todos os efeitos: **`docs/LORE_E_BANCO_DE_DADOS.md`**.
- Expansível sem código via `Create > Kingdom > ...` (Event/Day/Ending/Character Definition).

### Mudanças estruturais
- **Removidos** (substituídos): `GameFlowController` → `DayFlowController`;
  `InteractionController` → `PlayerInteractor`; `ClickableActor` → `Interactable`;
  `MessengerIntroController` → `AudienceNpc` + `NpcSpawner`.
- Builder dividido em 3 arquivos: `BuilderUtils.cs` (helpers de bounds/colisão/UI),
  `CampaignDatabaseBuilder.cs` (todo o conteúdo narrativo), `ThroneRoomBuilder.cs`
  (cena + wiring; mesmo menu).
- **Colisão invisível** gerada pelo builder (BoxColliders de parede/chão por sala), pois os
  prefabs binários podem não ter colliders. `CharacterController` com stepOffset 0,4 sobe o estrado.
- Salas anexas "pulam" paredes coincidentes (a parede leste do salão serve de parede oeste
  do corredor/quartos — sem geometria duplicada/z-fighting).

---

## Fase 3 — Menu, créditos, cutscenes, correções 3D e estética medieval (2026-06-11)

Implementação completa do `NOVASFUNCIONALIDES.md` (melhoria de design, fluxo e polish).

### Correções de bugs reportados
- **Painel do mapa não abria**: o root `PlanningTable` ficava na origem do mundo e o
  auto-close por distância (4,5 m) fechava o painel no mesmo frame. Fix: pivô no lugar
  certo + collider local. Reforço: tecla **M** e botão HUD "PRINCIPADO [M]"
  (`KingdomStatusButtonUI`) alternam o painel em qualquer lugar da exploração.
- **Cama na parede**: pivô do wrapper + clamp por bounds contra a face interna da parede.
- **Pilar na frente da porta leste**: pilares agora em `{±20%, ±40%}` (nenhum em z=0).
- **Intro de lado**: wide anchor recentrado (x=0) + dolly frontal ao trono.

### Meta-fluxo novo (uma cena só)
`GameFlowManager` (Core) acima do `DayFlowController`:
menu medieval (vista 3D do salão + vinheta + JOGAR/SAIR) → fade → **dolly de 6 s da
porta ao trono** (intro do dia 1) → gameplay → dormir (fade p/ preto → resumo sobre
fundo escuro) → **acordar no salão de frente para o trono** (`ThroneWakeSpawn` +
plano frontal + fade-in) → final (`EndingUI` com "Continuar") → **créditos em rolagem**
(`CreditsUI`, pulável) → reload da cena → menu. `DayFlowController.Start` não inicia
mais o dia: `BeginCampaign()` + evento `CampaignEnded`.

### Scripts novos (47 no total agora)
`Core/GameFlowManager`, `UI/ScreenFaderUI`, `UI/MainMenuUI`, `UI/CreditsUI`,
`UI/KingdomStatusButtonUI`, `NPC/NpcVisualFactory`, `Editor/PortraitGenerator`.

### Personagens e diálogo
- NPCs deixaram de ser cápsulas cruas: corpo + manto + cabeça + capuz nas cores do
  personagem (`NpcVisualFactory`; collider único no root — trocar a fábrica = trocar visual).
- **Retratos 2D procedurais** (256×320, "miniatura heráldica") gerados pelo
  `PortraitGenerator` em `Assets/Art/Portraits/PORTRAIT_<id>.png` — **só se não existir**
  (arte final substitui o arquivo). `CharacterDefinitionSO.portrait` + `DialogueLine.speaker`
  (resolvido automaticamente pelo helper `Line` do CampaignDatabaseBuilder) +
  moldura de retrato no `DialoguePanelUI`.

### Estética/identidade (builder)
Estandartes heráldicos procedurais (vinho=salão, azul=quarto, verde=estratégia),
placas TMP 3D sobre portas ("Aposentos Reais", "Sala de Estratégia", "Aposentos ›"),
spot dedicado ao trono, velas com luz curta (`CreateTorchLight` ganhou range/intensity),
tapete até o estrado, quarto (travesseiro, criado-mudo + vela, baú) e sala de estratégia
(vela na mesa, tapete) decorados. UI com `AddOrnateFrame` (contorno duplo + cantoneiras),
botões com hover dourado, resumo do dia sobre backdrop escuro.

### Docs
`docs/DIRECAO_DE_ARTE.md`, `docs/FLUXO_DE_JOGO.md`, `docs/CORRECOES_E_PENDENCIAS.md`.

### ⚠️ Não testado no Unity ainda
Primeiro passo da próxima sessão: `Tools > Build Throne Room` (2× para idempotência)
e jogar o ciclo completo. Checklist de teste em `docs/CORRECOES_E_PENDENCIAS.md`.

---

## Estado atual — 47 scripts em `Assets/Scripts/`

| Pasta | Scripts | Papel |
|---|---|---|
| `Kingdom/` | `KingdomVariable`, `KingdomEffect`, `KingdomStateManager`, `DayLedger` | Estado do reino + crônica do dia (deltas/consequências p/ resumo do sono) |
| `Events/` | `EventDefinitionSO`, `DecisionChoice`, `EventCondition`, `EventManager`, `CharacterDefinitionSO`, `DayDefinitionSO` (+`AudienceSlot`), `CampaignDefinitionSO` | Dados autorais + única ponte escolha→estado (`ChoiceResolved`) |
| `Endings/` | `EndingDefinitionSO`, `EndingEvaluator` | Finais data-driven (tipo, condições, prioridade, fallback) |
| `Dialogue/` | `DialogueLine`, `DialogueManager` | Sequências de falas (clique/Espaço; clique no typewriter completa a linha) |
| `Decisions/` | `DecisionManager` | Apresenta escolhas e resolve via EventManager |
| `NPC/` | `AudienceNpc`, `NpcSpawner`, `NpcVisualFactory` | Entrada/saída por waypoints; spawn do NPC composto (corpo/manto/cabeça) por personagem |
| `Player/` | `PlayerController`, `PlayerInteractor` | 1ª pessoa (CharacterController + mouse look + cursor lock); raycast central + prompt + E/clique |
| `Interaction/` | `Interactable`, `BedInteractable`, `PlanningBoardInteractable` | Base de interação; cama (dormir/bloqueio); mesa (abre/fecha painel, auto-fecha à distância) |
| `Cameras/` | `CameraDirector` | Segue a cabeça do jogador (LateUpdate) + transições pose-based para anchors |
| `Core/` | `DayFlowController`, `GameFlowManager` | Loop da campanha (dias → audiências → sono → resumo → final) + meta-fluxo (menu → jogo → créditos → menu) |
| `UI/` | `DialoguePanelUI` (c/ retrato), `ChoicePanelUI`, `VariablesPanelUI`, `VariableRowUI`, `NotificationUI` (autoHide), `ConsequenceUI`, `DaySummaryUI`, `EndingUI`, `InteractionPromptUI`, `CrosshairUI`, `DayBannerUI`, `KingdomUiText`, `ScreenFaderUI`, `MainMenuUI`, `CreditsUI`, `KingdomStatusButtonUI` | Apresentação; UI nunca escreve no estado |
| `Editor/` | `ThroneRoomBuilder`, `CampaignDatabaseBuilder`, `BuilderUtils`, `PortraitGenerator` | Geração da cena, do banco de dados, retratos procedurais e helpers (só Editor) |

Valores iniciais do reino: L 55 · APo 50 · AP 45 · M 30 · R 50 · Ri 50 · FM 45 · E 60.

---

## Restrições do ambiente (NÃO ESQUECER)

- Claude Code roda em **WSL**; o Unity Editor é Windows — **não dá para compilar/testar pelo CLI**.
  Toda mudança de cena via editor scripts; validação final é sempre do usuário no Editor.
- Prefabs do Modular Castle: binários → usar `BuilderUtils.ProbeBounds`/`MeasureBounds`.
- Built-in RP, Input legado (`Input.GetAxis`/`GetMouseButtonDown`), TMP 3.0.6 + uGUI.
  **Não adicionar pacotes** (`Packages/manifest.json` intocado).
- Sem modelos humanoides: NPCs = cápsulas coloridas; jogador invisível (1ª pessoa).

## Pendências e avisos conhecidos

- **A Fase 2 ainda não foi testada pelo usuário no Unity** (a Fase 1 foi). Primeiro passo da
  próxima sessão: abrir o Unity, rodar `Tools > Build Throne Room` e jogar o loop completo.
- A cena antiga em disco referencia scripts removidos → avisos de "missing script" até o rebuild (normal).
- Orientação de tochas/cama/portas é estimada por bounds — pode pedir ajuste visual fino.
- O builder **sobrescreve o conteúdo** dos assets gerados (EVT_001–012, V01–V04, dias, finais,
  personagens, campanha); assets criados manualmente pelo usuário não são tocados.
- **Nada foi commitado no git** (commits existentes: `bd45245 setup inicial`, `d052275 ajuste no castelo`).
- Fora de escopo até agora (docs preveem): save/load JSON, áudio, Bootstrap.unity, modelos 3D de personagens.

## Próximos passos sugeridos

1. Testar a Fase 2 no Editor e corrigir o que o teste revelar (tochas, cama, alcance de interação).
2. Commitar o trabalho das fases 1–2.
3. Polimento: áudio ambiente, fade de tela ao dormir, retratos/modelos de personagens.
4. Save/load JSON (previsto em `docs/pre-producao/03_DOCUMENTO_TECNICO.md`).
