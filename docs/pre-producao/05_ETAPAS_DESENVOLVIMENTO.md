# Etapas de Desenvolvimento

## Visao Geral

O desenvolvimento deve seguir uma ordem que proteja o escopo:

1. base tecnica
2. primeira cena funcional
3. loop de decisao completo
4. expansao controlada de conteudo

## Etapa 0: Preparacao do Projeto

Objetivo:

- sair do estado atual de prototipo de assets para uma base jogavel organizada

Tarefas:

- criar `Bootstrap.unity` e `ThroneRoom.unity`
- reorganizar estrutura de pastas
- definir convencoes de nomes
- criar `GameConfig`
- importar / posicionar a sala do trono a partir dos assets existentes
- criar prefab principal da mensageira

Entregavel:

- projeto com cenas e pastas base prontas

## Etapa 1: Prototipo da Primeira Cena

Objetivo:

- fazer a sequencia porta -> caminhada -> clique -> dialogo

Tarefas:

- posicionar spawn da mensageira
- definir marker de parada
- configurar camera inicial
- configurar camera frontal
- implementar clique no NPC
- mostrar prompt de interacao
- abrir dialogo com texto introdutorio

Entregavel:

- vertical slice sem escolhas, mas com introducao completa

## Etapa 2: Sistema de Variaveis

Objetivo:

- tornar o reino um estado legivel e alteravel

Tarefas:

- criar enum de variaveis
- criar `KingdomStateService`
- configurar painel visual das variaveis
- criar metodo de aplicar delta
- implementar clamp e eventos de atualizacao de UI

Entregavel:

- variaveis visiveis e testaveis em runtime

## Etapa 3: Sistema de Dialogo e Escolhas

Objetivo:

- fechar o loop basico do jogo

Tarefas:

- implementar `DialogueDirector`
- implementar efeito de digitacao
- implementar `ChoicePanelController`
- integrar botoes de escolha com aplicacao de consequencia
- mostrar resumo numerico apos escolha

Entregavel:

- primeira decisao funcional com feedback completo

## Etapa 4: Sistema de Eventos Dirigidos

Objetivo:

- permitir que o prototipo tenha sequencia de eventos sem hardcode de cena

Tarefas:

- criar `EventDefinitionSO`
- criar `EventDirector`
- criar `EventQueueBuilder`
- cadastrar `4 a 6` eventos do MVP
- implementar regras simples de fila e bloqueio

Entregavel:

- mini-campanha jogavel dentro da sala do trono

## Etapa 5: Regras de Fim e Resumo

Objetivo:

- dar fechamento ao prototipo

Tarefas:

- implementar `EndingEvaluator`
- criar overlay de fim
- definir rotulos de estilo de governo
- exibir resumo das variaveis finais

Entregavel:

- MVP com inicio, meio e fim

## Etapa 6: Polimento do MVP

Objetivo:

- transformar o prototipo em demo apresentavel

Tarefas:

- adicionar trilha e SFX
- polir iluminacao
- ajustar timing de camera
- revisar tipografia e layout da UI
- balancear deltas de eventos
- corrigir bugs de fluxo

Entregavel:

- vertical slice pronta para validacao interna

## Etapa 7: Expansao para Sistema Completo

Objetivo:

- preparar multiplos capitulos e personagens

Tarefas:

- criar `ChapterDefinitionSO`
- adicionar novos apresentadores de eventos
- criar eventos condicionais
- adicionar save/load
- ampliar finais
- introduzir novas salas, se necessario

Entregavel:

- fundacao do jogo completo

## Sequencia Minima de Implementacao

Se houver apenas um desenvolvedor e prazo curto, a ordem obrigatoria e:

1. `Bootstrap`
2. `ThroneRoom`
3. camera
4. mensageira
5. clique
6. dialogo
7. variaveis
8. primeira escolha
9. eventos seguintes
10. resumo final
