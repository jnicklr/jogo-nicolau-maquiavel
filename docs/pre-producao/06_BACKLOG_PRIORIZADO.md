# Backlog Priorizado

## Legenda

- Prioridade `P0`: obrigatorio para MVP
- Prioridade `P1`: importante para demo forte
- Prioridade `P2`: desejavel pos-MVP

## MVP - P0

| ID | Item | Resultado esperado | Dependencias |
| --- | --- | --- | --- |
| P0-01 | Criar `Bootstrap.unity` | fluxo inicial estavel | nenhuma |
| P0-02 | Criar `ThroneRoom.unity` propria | cena jogavel separada da demo | P0-01 |
| P0-03 | Montar sala do trono | ambiente base legivel | P0-02 |
| P0-04 | Criar `GameSession` | estado persistente em runtime | P0-01 |
| P0-05 | Criar `KingdomStateService` | variaveis funcionais | P0-04 |
| P0-06 | Criar HUD de variaveis | estado visivel ao jogador | P0-05 |
| P0-07 | Implementar entrada da mensageira | sequencia inicial funcional | P0-03 |
| P0-08 | Implementar prompt de clique | tutorial legivel | P0-07 |
| P0-09 | Implementar `ClickableActor` | interacao com NPC | P0-08 |
| P0-10 | Implementar `CameraDirector` | troca de enquadramento | P0-03 |
| P0-11 | Implementar `DialogueDirector` | dialogo funcional | P0-09 |
| P0-12 | Implementar `ChoicePanelController` | escolhas selecionaveis | P0-11 |
| P0-13 | Criar `EventDefinitionSO` | dados de evento editaveis | P0-04 |
| P0-14 | Implementar `EventDirector` | loop de evento funcional | P0-11, P0-12, P0-13 |
| P0-15 | Implementar `OutcomeResolver` | aplicacao de deltas | P0-05, P0-14 |
| P0-16 | Cadastrar primeira decisao | teste do conceito | P0-14 |
| P0-17 | Cadastrar mais 3 a 5 eventos | mini-arco jogavel | P0-16 |
| P0-18 | Implementar tela de resumo final | encerramento do MVP | P0-17 |
| P0-19 | Implementar checagem de derrota | falha legivel | P0-15 |
| P0-20 | Revisao de fluxo e bugs criticos | demo reproduzivel | todos anteriores |

## Melhorias Importantes - P1

| ID | Item | Resultado esperado | Dependencias |
| --- | --- | --- | --- |
| P1-01 | Adicionar trilha e SFX | atmosfera mais forte | P0-20 |
| P1-02 | Polir iluminacao da sala | cena menos generica | P0-03 |
| P1-03 | Adicionar retratos de personagens | dialogo mais expressivo | P0-11 |
| P1-04 | Adicionar animacao de typewriter refinada | leitura mais elegante | P0-11 |
| P1-05 | Criar historico curto de escolhas | leitura de consequencia acumulada | P0-15 |
| P1-06 | Implementar save/load unico | retomada de sessao | P0-18 |
| P1-07 | Introduzir segundo apresentador de eventos | variedade dramatica | P0-17 |
| P1-08 | Criar regras condicionais de eventos | ramificacao inicial real | P0-17 |
| P1-09 | Criar overlay de conceito de Maquiavel apos capitulo | reforco educacional | P0-18 |
| P1-10 | Melhorar transicoes de camera com blend | polimento cinematografico | P0-10 |

## Futuro - P2

| ID | Item | Resultado esperado | Dependencias |
| --- | --- | --- | --- |
| P2-01 | Sistema de capitulos completos | campanha longa | P1-08 |
| P2-02 | Sala do conselho como nova cena | variedade espacial | P1-10 |
| P2-03 | Quarto real e sala de guerra | expansao de ambientacao | P2-01 |
| P2-04 | Sistema de faccoes detalhado | politica mais profunda | P2-01 |
| P2-05 | Voice acting parcial | presenca dramatica | P1-03 |
| P2-06 | Biblioteca de 30+ eventos | rejogabilidade | P2-01 |
| P2-07 | Finais ilustrados | payoff narrativo | P2-01 |
| P2-08 | Variantes sazonais e crises externas | dinamica macro | P2-04 |
| P2-09 | Ferramenta de importacao de eventos | pipeline de conteudo escalavel | P2-06 |
| P2-10 | Sistema de analytics educacional | leitura pedagogica | P1-06 |

## Recomendacao de Execucao

Se o time for pequeno:

- fechar `P0` inteiro antes de tocar em `P1`
- liberar `P1-01`, `P1-02` e `P1-10` logo apos a jogabilidade fechar
- deixar `P2` completamente fora do sprint do MVP

