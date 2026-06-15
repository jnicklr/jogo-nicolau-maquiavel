# Fluxo de Jogo — O Príncipe de Valdorno

> Fluxo completo após a Fase 3. Tudo acontece em **uma única cena**
> (`ThroneRoom.unity`); o "voltar ao menu" é o reload da cena.

## Visão geral

```
Play (Unity)
└─ GameFlowManager (MainMenu → Playing → Credits)
   ├─ MENU INICIAL: câmera no MenuView (vista do salão), vinheta, título,
   │  JOGAR / SAIR — fade-in de abertura
   ├─ [JOGAR] → fade p/ preto → DayFlowController.BeginCampaign()
   │
   ├─ DIA 1 (intro cinematográfica)
   │  ├─ dolly 6 s: porta principal → plano FRONTAL do trono (fade-in junto)
   │  ├─ transição p/ plano alto centrado; Isabetta entra e para diante do trono
   │  ├─ "Clique no mensageiro para conversar" → câmera fecha no NPC
   │  └─ diálogo (retrato 2D + nome + typewriter) → 4 escolhas → consequência
   │
   ├─ EXPLORAÇÃO (1ª pessoa: WASD + mouse, E interage, M painel do principado)
   │  ├─ 4 audiências/dia (NPC entra, aguarda, jogador interage)
   │  ├─ mesa de estratégia: abre painel das 8 variáveis (fecha ao se afastar)
   │  └─ botão HUD "PRINCIPADO [M]" visível durante exploração
   │
   ├─ DORMIR (após a 4ª audiência, na cama do quarto)
   │  ├─ fade p/ preto (1,2 s) → resumo do dia sobre fundo escuro → [Continuar]
   │  ├─ derrota de checkpoint? → tela de final
   │  └─ senão → DIA SEGUINTE: jogador acorda NO SALÃO, DE FRENTE para o trono,
   │     câmera no plano frontal da intro, fade-in → hold → transição p/ 1ª pessoa
   │
   ├─ FINAIS: derrota imediata (Estabilidade 0) | checkpoint (ao dormir) |
   │  finais de campanha (após o dia 3, sempre há um via fallback)
   │  └─ EndingUI: título + narrativa + valores finais → [Continuar]
   │
   └─ CRÉDITOS: rolagem de baixo para cima (clique/Esc pula)
      └─ fade p/ preto → reload da cena → MENU INICIAL (estado zerado)
```

## Quem é dono de quê

| Sistema | Responsabilidade |
|---|---|
| `GameFlowManager` (`Core/`) | Meta-estados MainMenu/Playing/Credits; fades de abertura; ouvir `DayFlowController.CampaignEnded`; reload p/ menu |
| `DayFlowController` (`Core/`) | Loop de dias/audiências/sono/finais (inalterado conceitualmente); `BeginCampaign()` é o ponto de entrada |
| `CameraDirector` (`Cameras/`) | Anchors (menu, dolly, wide, NPC) + `PlayDolly(from, to, dur, cb)` + follow |
| `ScreenFaderUI` (`UI/`) | Cortina preta (topo do Canvas); bloqueia cliques enquanto visível |
| `MainMenuUI` / `CreditsUI` (`UI/`) | Apresentação pura; callbacks p/ o GameFlowManager |
| `KingdomStatusButtonUI` (`UI/`) | Tecla M + botão HUD → `VariablesPanelUI.Toggle()` |

## Acesso ao painel do principado (bug corrigido)

O painel não abria porque o root `PlanningTable` ficava na **origem do mundo** e o
auto-fechamento por distância (`> 4,5 m`) disparava no mesmo frame. Corrigido no
builder (pivô na mesa). Além da mesa, **M** e o **botão HUD** alternam o painel em
qualquer lugar durante a exploração; só o que foi aberto **pela mesa** fecha por
distância.
