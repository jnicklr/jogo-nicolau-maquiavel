# Correções e Pendências — Fase 3

## Correções realizadas

1. **Painel do mapa/pontuação não abria** — causa raiz: o GameObject `PlanningTable`
   era criado na origem do mundo (filhos/collider em coordenadas de mundo), e o
   `PlanningBoardInteractable` fecha o painel quando o jogador está a mais de 4,5 m
   de `transform.position` → fechava no mesmo frame em que abria. Corrigido: pivô do
   root na posição real da mesa + collider em coordenadas locais. Reforço: tecla **M**
   e botão HUD abrem o painel de qualquer lugar.
2. **Cama atravessando a parede norte do quarto** — pivô do wrapper corrigido +
   clamp pós-posicionamento: se `bounds.max.z` da cama invadir a face interna da
   parede, a cama é recuada (robusto para o prefab binário).
3. **Pilar bloqueando a porta leste do salão** (caminho para o quarto) — pilares
   movidos de `{−25%, 0, +25%}` para `{±20%, ±40%}` da profundidade (nenhum em z=0);
   tochas reposicionadas para `{±15%, ±35%}`.
4. **Intro "de lado"** — `CameraAnchor_WideIntro` recentrado (x: 2,6 → 0) e a intro
   agora começa com dolly frontal ao trono (`IntroDollyStart/End`).
5. **Acordar de frente para a cama** — substituído: o jogador acorda no salão
   (`ThroneWakeSpawn`, fora do eixo dos NPCs) com a câmera no plano frontal do trono.

## Decisões técnicas novas (continuam valendo)

- Menu, créditos e fades vivem no `GameFlowManager` (meta-fluxo), **acima** do
  `DayFlowController` (loop de dias). Voltar ao menu = reload da cena.
- `ScreenFaderUI` é sempre o último irmão do Canvas (cobre tudo).
- Estandartes/placas são decorativos (sem colliders, topo ≤ 3,15 m).
- Retratos: gerados pelo `PortraitGenerator` **só se o PNG não existir** —
  arte final pode substituir os arquivos em `Assets/Art/Portraits/`.
- Falas ganham o `CharacterDefinitionSO` automaticamente: o helper `Line` do
  `CampaignDatabaseBuilder` resolve o falante pelo `displayName`.

## Pendências futuras

- **Testar a Fase 3 no Unity** (rodar `Tools > Build Throne Room` 2× e jogar o ciclo
  completo: menu → intro → 3 dias → final → créditos → menu).
- Áudio (ambiente, passos, UI) — pastas prontas, nada importado.
- Save/load JSON (previsto em `docs/pre-producao/03_DOCUMENTO_TECNICO.md`).
- Modelos humanoides finais (basta trocar `NpcVisualFactory`) e retratos ilustrados
  (substituir PNGs).
- Ajuste visual fino que só o Editor revela: alturas de tocha/estandarte vs. prefabs
  binários, enquadramento exato do dolly, kerning do título do menu.
- Possível fonte medieval TMP (exigiria importar .ttf novo — hoje só LiberationSans).
