# Documento Tecnico Inicial

## 1. Diretriz Tecnica

Objetivo:

- construir um MVP em Unity com baixissima ambiguidade de implementacao;
- evitar sobreengenharia;
- manter uma arquitetura clara para escalar eventos, capitulos e finais.

Decisoes fechadas para o MVP:

- Unity `2023.1.22f1`
- pipeline de renderizacao: Built-in Render Pipeline
- plataforma primaria: PC
- dados autorais: `ScriptableObjects`
- persistencia de save: `JSON`
- cena jogavel inicial unica: `ThroneRoom`
- sem livre exploracao no MVP

## 2. Estrutura Recomendada de Pastas

```text
Assets/
  Art/
    Environment/
    Characters/
    Props/
    Materials/
    Textures/
    VFX/
  Audio/
    Music/
    SFX/
  Data/
    Events/
    Dialogues/
    Characters/
    Chapters/
    Variables/
  Prefabs/
    Characters/
    Environment/
    UI/
    Cameras/
  Scenes/
    Bootstrap.unity
    ThroneRoom.unity
  Scripts/
    Core/
    SceneFlow/
    Kingdom/
    Events/
    Dialogue/
    Decisions/
    Cameras/
    UI/
    NPC/
    Save/
    Audio/
    Utility/
  UI/
    Sprites/
    Fonts/
    Themes/
```

Migracao dos assets atuais:

- `Assets/Modular Castle` pode permanecer como origem bruta;
- o conteudo usado no jogo deve ser prefabado e movido conceitualmente para `Art/` e `Prefabs/`;
- o trono deve ser tratado como prop principal de `Art/Props/Throne`.

## 3. Fluxo de Cenas

### Cena `Bootstrap.unity`

Responsabilidades:

- iniciar servicos persistentes;
- carregar configuracao inicial;
- instanciar `GameSession`;
- abrir `ThroneRoom.unity`.

### Cena `ThroneRoom.unity`

Responsabilidades:

- tocar a introducao cinematica;
- executar o tutorial com a mensageira;
- rodar o loop de dialogo e escolhas;
- aplicar consequencias nas variaveis;
- disparar resumo final do MVP.

### Fluxo detalhado do MVP

1. `Bootstrap` inicia.
2. `GameSession` e criado com estado inicial do reino.
3. `ThroneRoom` carrega.
4. `ThroneRoomSequenceController` dispara camera inicial.
5. `MessengerIntroController` move Isabetta da porta ate o marker.
6. `InteractionPromptController` exibe prompt.
7. Jogador clica em `ClickableActor`.
8. `CameraDirector` troca para camera frontal.
9. `DialogueDirector` roda a conversa inicial.
10. `EventDirector` apresenta a primeira decisao.
11. `OutcomeResolver` aplica efeitos.
12. `HUDController` atualiza variaveis.
13. `EventQueueBuilder` decide o proximo evento.
14. Ao fim da fila, `EndingEvaluator` mostra resumo final.

## 4. Modelo de Dados

## 4.1 Principio

Separar:

- dados autorais estaticos;
- estado runtime;
- persistencia de sessao.

### Dados autorais estaticos

Usar `ScriptableObjects` para:

- eventos
- capitulos
- personagens
- definicoes de variavel
- sequencias de dialogo

### Estado runtime

Usar classes serializaveis em memoria para:

- valor atual das variaveis
- historico de escolhas
- fila de eventos
- flags de eventos vistos
- capitulo atual

### Persistencia

Usar `JSON` para:

- salvar o snapshot do `GameState`
- opcionalmente exportar log de teste

Decisao:

- eventos nao serao authored em JSON no MVP;
- JSON fica restrito a save/load e debug export.

## 4.2 ScriptableObjects sugeridos

### `KingdomVariableDefinitionSO`

Campos:

- `VariableType`
- `DisplayName`
- `MinValue`
- `MaxValue`
- `StartValue`
- `Icon`
- `Color`
- `Description`

### `DialogueSequenceSO`

Campos:

- `SequenceId`
- `List<DialogueLineData>`
- `CanSkipTypewriter`
- `AutoAdvanceDelayOptional`

### `CharacterDefinitionSO`

Campos:

- `CharacterId`
- `DisplayName`
- `Role`
- `Portrait`
- `DefaultVoiceStyle`
- `DefaultAnimationProfile`

### `EventDefinitionSO`

Campos:

- `EventId`
- `Title`
- `Category`
- `Speaker`
- `IntroSequence`
- `QuestionText`
- `List<DecisionOptionData>`
- `List<EventConditionData>`
- `List<string> Tags`
- `bool Mandatory`
- `int ChapterIndex`

### `ChapterDefinitionSO`

Campos:

- `ChapterId`
- `DisplayName`
- `IntroSequence`
- `List<EventDefinitionSO> MandatoryEvents`
- `List<EventDefinitionSO> OptionalEvents`
- `List<EndingRuleData> FailureChecks`

## 4.3 Runtime data classes

### `GameState`

Campos:

- `CurrentChapterId`
- `Dictionary<KingdomVariableType, int> Variables`
- `HashSet<string> SeenEvents`
- `List<string> EventHistory`
- `List<ChoiceHistoryEntry>`
- `bool IntroCompleted`

### `DecisionOptionData`

Campos:

- `OptionId`
- `Label`
- `Description`
- `List<VariableDeltaData> Deltas`
- `DialogueSequenceSO ConsequenceSequence`
- `List<StateFlagChangeData> Flags`
- `List<string> UnlockTags`

### `VariableDeltaData`

Campos:

- `VariableType`
- `Delta`

## 5. Modulos e Classes Sugeridas

## 5.1 Core

### `GameSession`

Tipo:

- `MonoBehaviour` persistente com `DontDestroyOnLoad`

Responsabilidades:

- manter `GameState`;
- expor referencias aos servicos principais;
- oferecer `InitializeNewGame()`.

### `GameConfig`

Tipo:

- asset de configuracao

Responsabilidades:

- apontar capitulo inicial;
- apontar valores default;
- registrar assets de dados obrigatorios.

## 5.2 Scene Flow

### `SceneFlowManager`

Responsabilidades:

- carregar cenas assincronamente;
- abrir `Bootstrap`, `ThroneRoom` e futuras cenas;
- expor `LoadScene(SceneId id)`.

### `Bootstrapper`

Responsabilidades:

- levantar `GameSession`;
- validar referencias de configuracao;
- chamar `SceneFlowManager`.

## 5.3 Kingdom

### `KingdomStateService`

Responsabilidades:

- leitura e escrita das variaveis;
- clamp de valores;
- notificacao de mudanca para UI;
- reset do estado.

Metodos obrigatorios:

- `GetValue(type)`
- `ApplyDeltas(list)`
- `SetValue(type, value)`
- `GetSnapshot()`

### `EndingEvaluator`

Responsabilidades:

- checar regras de derrota;
- calcular rotulo final do MVP;
- informar `EndingType`.

## 5.4 Events

### `EventDirector`

Responsabilidades:

- controlar inicio e fim de cada evento;
- pedir ao `DialogueDirector` para abrir o texto;
- mandar o `ChoicePanelController` exibir opcoes;
- receber a escolha do jogador.

### `EventQueueBuilder`

Responsabilidades:

- montar a fila do capitulo;
- filtrar eventos por condicao;
- evitar repeticoes indevidas.

### `EventConditionEvaluator`

Responsabilidades:

- validar thresholds;
- validar flags;
- validar capitulo e eventos anteriores.

### `OutcomeResolver`

Responsabilidades:

- aplicar `VariableDeltaData`;
- marcar eventos vistos;
- chamar consequencia narrativa;
- devolver um `OutcomeSummary`.

## 5.5 Dialogue

### `DialogueDirector`

Responsabilidades:

- tocar sequencias de dialogo;
- enviar linhas para a UI;
- emitir callback quando a sequencia termina.

### `TypewriterTextPresenter`

Responsabilidades:

- animar texto;
- permitir skip parcial;
- informar fim de animacao.

## 5.6 Decisions

### `DecisionController`

Responsabilidades:

- receber opcoes do evento atual;
- habilitar botoes;
- impedir segunda confirmacao;
- emitir a opcao escolhida.

## 5.7 Cameras

### `CameraDirector`

Responsabilidades:

- alternar entre anchors ou `CinemachineVirtualCamera`, se a equipe optar por usar Cinemachine;
- controlar tempo de blend;
- responder a pedidos de foco.

Decisao:

- se o time quiser reduzir codigo de camera, usar Cinemachine e encapsular o acesso dentro do `CameraDirector`;
- a logica de jogo nao deve depender diretamente de componentes Cinemachine.

### `CameraAnchor`

Responsabilidades:

- marcar pontos de enquadramento:
  - `WideIntro`
  - `MessengerFront`
  - `DecisionFocus`

## 5.8 NPC

### `MessengerIntroController`

Responsabilidades:

- tocar animacao de caminhada;
- mover a mensageira via `NavMeshAgent` ou tween dirigido;
- disparar evento quando chegar ao ponto final.

### `ClickableActor`

Responsabilidades:

- responder a raycast;
- checar se o ator esta clicavel;
- disparar `OnActorClicked`.

## 5.9 UI

### `HUDController`

Responsabilidades:

- atualizar painel de variaveis;
- acionar feedbacks de ganho e perda.

### `InteractionPromptController`

Responsabilidades:

- mostrar e esconder prompt contextual.

### `DialoguePanelController`

Responsabilidades:

- mostrar nome, texto e hint de avancar.

### `ChoicePanelController`

Responsabilidades:

- criar botoes dinamicamente;
- apresentar de `2 a 4` opcoes;
- retornar selecao.

### `OutcomeToastController`

Responsabilidades:

- exibir `+/-` das variaveis alteradas;
- exibir frase curta de consequencia.

### `EndingPanelController`

Responsabilidades:

- mostrar resumo final do prototipo;
- listar estilo de governo;
- permitir reiniciar.

## 5.10 Save

### `SaveLoadService`

Responsabilidades:

- serializar `GameState` em JSON;
- salvar em `Application.persistentDataPath`;
- carregar save unico do MVP.

Fica fora do corte minimo:

- multiplos slots;
- cloud sync.

## 6. Eventos e Dados: Fluxo de Execucao

Fluxo de um evento:

1. `EventDirector` recebe `EventDefinitionSO`.
2. `DialogueDirector` roda `IntroSequence`.
3. `ChoicePanelController` mostra `DecisionOptionData`.
4. Jogador escolhe.
5. `OutcomeResolver` aplica deltas no `KingdomStateService`.
6. `OutcomeToastController` exibe resultado.
7. `DialogueDirector` roda `ConsequenceSequence`.
8. `EndingEvaluator` checa derrota.
9. `EventQueueBuilder` fornece o proximo evento.

## 7. Cena Inicial: Especificacao de Implementacao

Componentes obrigatorios em `ThroneRoom.unity`:

- `ThroneRoomSequenceController`
- `CameraDirector`
- `MessengerIntroController`
- `InteractionPromptController`
- `DialoguePanelController`
- `ChoicePanelController`
- `HUDController`
- `EventDirector`
- `AudioManager`

GameObjects obrigatorios:

- `PlayerAnchor`
- `Throne`
- `MainDoorSpawn`
- `MessengerStopPoint`
- `CameraAnchor_WideIntro`
- `CameraAnchor_MessengerFront`
- `UIRoot`

## 8. Regras de Implementacao

- toda regra de negocio deve ficar fora da UI;
- nenhum prefab de UI deve aplicar delta diretamente no estado;
- nenhum `MonoBehaviour` isolado deve guardar a verdade do reino;
- os dados dos eventos devem ser editaveis sem recompilar codigo;
- nomes de eventos e variaveis devem ser estaveis para save e debug.

## 9. Ferramentas Recomendadas

- TextMeshPro
- Unity NavMesh
- opcional: Cinemachine
- opcional: Odin Inspector ou ferramentas editoriais futuras, mas nao necessarias no MVP

## 10. Riscos Tecnicos e Mitigacoes

Risco:

- acoplamento excessivo entre dialogo, UI e regra

Mitigacao:

- `EventDirector` orquestra, `OutcomeResolver` resolve, UI apenas apresenta

Risco:

- dados hardcoded em script

Mitigacao:

- authoring em `ScriptableObjects`

Risco:

- camera depender da cena demo atual

Mitigacao:

- criar `ThroneRoom.unity` propria e tratar `castleDemo` apenas como referencia

Risco:

- escopo crescer antes da vertical slice

Mitigacao:

- fechar MVP com uma unica cena, uma NPC principal e poucos eventos

