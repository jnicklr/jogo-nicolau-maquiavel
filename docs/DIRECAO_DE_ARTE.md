# Direção de Arte — O Príncipe de Valdorno

> Padrões visuais aplicados na Fase 3 (melhoria completa de design/estética).
> Toda a cena é gerada por `Tools > Build Throne Room` — qualquer ajuste visual
> deve ser feito nos builders (`Assets/Scripts/Editor/`), nunca no YAML da cena.

## Paleta

| Uso | Cor | Hex |
|---|---|---|
| Fundo de painéis (PanelBg) | preto-arroxeado translúcido | `#161417` |
| Dourado (títulos, molduras, brasões) | ouro envelhecido | `#B08D57` |
| Pergaminho (texto/corpo) | bege | `#D9C6A3` |
| Vinho (salão do trono, mantos) | vinho profundo | `#5E1F2A` |
| Madeira escura (móveis, hastes) | marrom | `#3A2A21` |
| **Azul real (quarto do rei)** | | `#23304E` |
| **Verde floresta (sala de estratégia)** | | `#2E4A2C` |

## Identidade por ambiente (clareza de localização)

- **Salão do trono** — vinho + ouro: estandartes flanqueando o trono e nos pilares,
  tapete da porta ao estrado, spot quente dedicado ao trono (ponto focal), tochas nas
  laterais, guardas decorativos. Placa "Aposentos ›" sobre a porta leste.
- **Corredor** — placas TMP 3D douradas sobre cada porta ("Aposentos Reais" /
  "Sala de Estratégia") + estandartes na cor da sala de destino ao lado das portas.
- **Quarto do rei** — azul real: estandarte azul sobre a cama, criado-mudo com vela
  (luz quente de curto alcance), baú, travesseiro, tapete; iluminação mais íntima.
- **Sala de estratégia** — verde floresta: estandarte verde, mesa com mapa de
  pergaminho e marcadores, vela sobre a mesa, estande de armas, tapete.

## Estandartes (heráldica procedural)

`ThroneRoomBuilder.BuildBanner`: haste de madeira + pano (caixa fina na cor da sala)
+ barra dourada inferior + brasão em losango dourado. Topo sempre ≤ 3,15 m (altura
das paredes ~3,2 m). Sem colliders (decoração pura).

## Iluminação

- Ambient flat `(0.25, 0.23, 0.26)` + direcional fraca azulada (luar).
- Tochas: point lights âmbar `(1, 0.72, 0.42)`; `CreateTorchLight(pos, parent, range, intensity)`
  permite velas (range 4, intensity ~0.85) e tochas (range 8, intensity 1.3).
- Spot do trono: `#FFD9A0`, intensity 2.2, ângulo 52°, sombras soft — único spot da cena.

## Câmera cinematográfica

- `CameraAnchor_IntroDollyStart/End`: dolly de 6 s da porta principal até plano frontal
  do trono (eixo x = 0, levemente contra-plongée). Usado na intro do dia 1 e (só o End)
  como plano de "acordar" dos dias 2+.
- `CameraAnchor_WideIntro`: plano alto centrado (x = 0) atrás do trono, usado enquanto
  a mensageira entra.
- `CameraAnchor_MenuView`: diagonal pela colunata mirando o trono — fundo vivo do menu.

## UI medieval

- Molduras: `BuilderUtils.AddOrnateFrame` = contorno dourado duplo (externo claro +
  interno escuro) + cantoneiras em losango nos 4 cantos (com `ignoreLayout`).
- Botões: base madeira `#3A2A21`, contorno dourado, hover dourado-claro `(1, 0.92, 0.72)`.
- Tipografia: LiberationSans (única fonte do projeto). Títulos em CAPS/bold/ouro com
  `characterSpacing`; corpo em pergaminho.
- Caixa de diálogo: retrato 2D com moldura ornamentada apoiado sobre a borda superior
  esquerda (estilo visual novel), nome em ouro, typewriter, indicador "»".

## Personagens (placeholders dignos)

- **NPCs 3D** — `NpcVisualFactory`: corpo-cápsula (cor do personagem) + manto/ombros
  (cor escurecida ×0.55) + cabeça (tom de pele `#C8A07E`) + capuz. Um único
  CapsuleCollider no root. Para substituir por modelos finais: trocar apenas a fábrica.
- **Retratos 2D** — `PortraitGenerator` (editor): PNG 256×320 procedural ("miniatura
  heráldica": gradiente na cor do personagem, busto em silhueta com rim light, gola em
  losango dourado, moldura ouro). Salvo em `Assets/Art/Portraits/PORTRAIT_<id>.png`
  **apenas se não existir** — substitua o arquivo por arte final e o builder a preserva.
