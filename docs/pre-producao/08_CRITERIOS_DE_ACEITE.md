# Criterios de Aceite

## 1. Cena da Sala do Trono

Concluida quando:

- existe uma cena `ThroneRoom.unity` propria;
- o trono esta visivel e centralizado como eixo da composicao;
- a porta principal e identificavel;
- existe um ponto de spawn da mensageira;
- existe um ponto de parada da mensageira;
- a cena roda sem erros de referencia no console ao abrir.

## 2. Sequencia de Entrada da Mensageira

Concluida quando:

- a mensageira nasce no ponto correto;
- caminha ate o marker final;
- para sem atravessar geometria;
- fica em estado de espera para interacao;
- a sequencia roda de forma identica em `3` execucoes consecutivas.

## 3. Prompt de Interacao

Concluido quando:

- o prompt aparece apenas apos a mensageira concluir a caminhada;
- o texto do prompt e legivel;
- o prompt desaparece ao iniciar a conversa;
- o prompt nao reaparece no meio da sequencia de dialogo.

## 4. Clique no NPC

Concluido quando:

- clicar no corpo clicavel da mensageira inicia a conversa;
- clicar fora dela nao inicia conversa;
- o ator nao responde ao clique antes da hora;
- apos um clique valido, nao e possivel iniciar a mesma conversa duas vezes em paralelo.

## 5. Sistema de Camera

Concluido quando:

- a cena inicia em enquadramento aberto;
- ao clicar no NPC, a camera transita para enquadramento frontal;
- a transicao nao atravessa paredes nem perde o alvo;
- o enquadramento final deixa o personagem e a UI legiveis;
- a camera pode retornar ou permanecer estavel durante as escolhas sem jitter.

## 6. Sistema de Dialogo

Concluido quando:

- a caixa de dialogo exibe nome e texto;
- o jogador consegue avancar as falas;
- o sistema suporta ao menos `6` falas seguidas;
- nao ha sobreposicao de falas;
- o fim da sequencia chama corretamente o proximo passo do fluxo.

## 7. Sistema de Escolhas

Concluido quando:

- um evento consegue exibir de `2 a 4` opcoes;
- cada opcao pode ser clicada uma unica vez;
- a escolha selecionada e registrada;
- as demais opcoes sao desabilitadas apos confirmacao;
- a escolha dispara a consequencia correta.

## 8. Sistema de Variaveis do Reino

Concluido quando:

- todas as `8` variaveis existem no estado runtime;
- os valores iniciam conforme configuracao do GDD;
- deltas positivos e negativos sao aplicados corretamente;
- os valores nao passam de `100` nem ficam abaixo de `0`;
- a UI reflete a mudanca no mesmo evento em que ela acontece.

## 9. Feedback de Consequencia

Concluido quando:

- ao escolher uma opcao, as variaveis alteradas sao destacadas;
- o jogador ve os sinais `+` e `-` corretos;
- aparece uma frase narrativa curta de consequencia;
- o feedback some sem travar o fluxo;
- o jogador entende o impacto da escolha sem abrir debug.

## 10. Sistema de Eventos

Concluido quando:

- o jogo consegue ler `EventDefinitionSO`;
- cada evento exibe titulo, contexto e escolhas;
- o sistema consegue encadear pelo menos `4` eventos;
- eventos vistos nao repetem sem permissao explicita;
- condicoes de desbloqueio basicas sao respeitadas.

## 11. Fila de Eventos do MVP

Concluida quando:

- apos o tutorial, o jogo apresenta a primeira decisao;
- depois da primeira decisao, apresenta mais `3 a 5` eventos;
- o fluxo chega ao fim sem dead-end;
- a ordem planejada e reprodutivel em uma nova partida.

## 12. Regras de Derrota

Concluidas quando:

- `Estabilidade <= 0` encerra a partida imediatamente;
- ao menos uma derrota de checkpoint pode ser simulada em testes;
- a tela de derrota explica, em uma frase, por que o principado colapsou;
- apos derrota, o jogador consegue reiniciar.

## 13. Resumo Final do MVP

Concluido quando:

- ao fim da fila de eventos, uma tela de resumo aparece;
- o resumo mostra valores finais das variaveis;
- o resumo classifica o estilo de governo em um dos rotulos previstos;
- o jogador consegue reiniciar a experiencia.

## 14. Authoring de Dados

Concluido quando:

- um designer consegue criar novo evento sem alterar codigo de regra;
- o evento novo aceita opcoes e deltas via asset;
- o evento novo pode ser inserido na fila do capitulo;
- campos obrigatorios estao documentados.

## 15. Save/Load do MVP

Concluido quando:

- o estado do jogo pode ser serializado em JSON;
- ao carregar, os valores do reino retornam corretamente;
- eventos vistos continuam marcados;
- o sistema nao corrompe a sessao quando o arquivo nao existe.

## 16. Qualidade Minima de Demo

A vertical slice so pode ser apresentada como MVP quando:

- roda do inicio ao fim sem erro bloqueante;
- o jogador entende o objetivo da experiencia;
- pelo menos duas filosofias de governo sao perceptiveis no resultado;
- existe atmosfera minima de sala do trono, com camera, UI e audio coerentes;
- a demo pode ser executada por uma pessoa nova sem explicacao verbal do time.

