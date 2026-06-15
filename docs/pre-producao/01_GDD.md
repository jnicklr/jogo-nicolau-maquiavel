# GDD Completo

## 1. Visao Geral

- Titulo provisorio: `O Principe: Trono e Estado`
- Genero: narrativa politica, RPG de decisao, estrategia leve, jogo educacional
- Plataforma inicial: PC
- Engine: Unity 3D
- Camera: cinematica fixa com transicoes dirigidas
- Modo: single-player
- Sessao alvo do MVP: 15 a 25 minutos
- Sessao alvo da campanha expandida: 2 a 4 horas

Premissa:

O jogador assume o papel de uma Alteza recem-entronizada em um principado fragil. Cada decisao politica, economica, militar ou social altera o equilibrio do Estado. O jogo ensina conceitos centrais de Maquiavel por meio de dilemas praticos, nao por exposicao academica.

Fantasia central:

- ocupar o centro do poder;
- interpretar sinais de lealdade, medo e conspiracao;
- decidir entre estabilidade, popularidade, riqueza e forca;
- aprender que governar exige aparencia, calculo e sacrificio.

## 2. Publico-Alvo

Primario:

- estudantes do ensino medio, tecnico e superior introdutorio;
- jogadores interessados em narrativa ramificada;
- publico com interesse em historia politica, filosofia politica e estrategia.

Secundario:

- professores buscando apoio ludico para aulas;
- publico de RPG narrativo e jogos de escolha.

Expectativa de acessibilidade:

- linguagem clara;
- textos politicos, mas sem academicismo excessivo;
- interface legivel;
- feedback numerico e narrativo imediato.

## 3. Objetivos de Aprendizagem

Ao final do jogo, o jogador deve compreender por experiencia:

- `virtu` como capacidade de agir com decisao e leitura do contexto;
- `fortuna` como risco, acaso e oportunidade fora do controle do governante;
- diferenca entre ser amado, ser temido e ser odiado;
- importancia da aparencia de virtude;
- custo politico de decisoes eficazes, mas moralmente ambivalentes;
- relacao entre povo, nobres, exercito e legitimidade;
- fragilidade da estabilidade do Estado.

## 4. Pilares de Design

### Pilar 1: Decisao com custo real

Toda escolha deve favorecer pelo menos uma frente e prejudicar outra.

### Pilar 2: Politica como equilibrio instavel

O jogo nao deve premiar uma estrategia unica. Mesmo caminhos fortes precisam gerar vulnerabilidades.

### Pilar 3: Aprendizado encarnado

Os conceitos de Maquiavel surgem das consequencias e do framing narrativo, nao de aula expositiva.

### Pilar 4: Escopo pequeno, estrutura expansivel

O MVP se passa em uma unica sala do trono, mas o modelo de dados deve permitir multiplos capitulos, eventos e finais.

### Pilar 5: Clareza de estado

O jogador sempre deve entender:

- qual problema esta sendo apresentado;
- o que pode ganhar ou perder;
- como o Estado esta reagindo.

## 5. Estrutura Geral da Experiencia

### Estrutura do jogo completo

- Prologo: ascensao ao trono
- Capitulo 1: consolidacao do poder interno
- Capitulo 2: povo, impostos e legitimidade
- Capitulo 3: nobres, faccoes e conspiracao
- Capitulo 4: guerra, diplomacia e fronteiras
- Capitulo 5: crise maior do Estado
- Epilogo: final conforme o modelo de governo construido

### Estrutura do MVP

- Boot
- Sala do trono
- Entrada do mensageiro
- Tutorial de clique e dialogo
- Primeira decisao politica
- Sequencia curta de 3 a 5 eventos
- Encerramento com resumo do estilo de governo atual

## 6. Loop Principal

### Loop micro

1. O jogo apresenta um problema politico.
2. Um personagem contextualiza o problema.
3. O jogador analisa variaveis e opcoes.
4. O jogador escolhe.
5. As variaveis mudam.
6. O jogo mostra a consequencia narrativa imediata.
7. O proximo evento e selecionado conforme regras e estado do reino.

### Loop macro

1. O jogador atravessa um capitulo.
2. O estado acumulado do reino abre ou fecha eventos.
3. Um checkpoint narrativo avalia riscos de colapso.
4. O jogo prossegue para o proximo capitulo ou dispara um final.

## 7. Regras de Estado do Reino

Todas as variaveis do reino usam escala `0 a 100`.

Valores iniciais do MVP:

| Variavel | Valor inicial |
| --- | ---: |
| Lealdade | 55 |
| Apoio Politico | 50 |
| Apoio Popular | 45 |
| Medo | 30 |
| Reputacao | 50 |
| Riqueza | 50 |
| Forca Militar | 45 |
| Estabilidade | 60 |

Regras:

- os valores sao clampados entre `0` e `100`;
- `Estabilidade` e uma variavel explicita no MVP, nao derivada;
- alteracoes aparecem imediatamente na UI;
- o jogo registra historico resumido das ultimas alteracoes.

Faixas de leitura:

| Faixa | Interpretacao |
| --- | --- |
| 0-19 | critica |
| 20-39 | baixa |
| 40-59 | instavel / media |
| 60-79 | forte |
| 80-100 | dominante |

## 8. Condicoes de Derrota e Vitoria

Derrota imediata:

- `Estabilidade <= 0`

Derrotas em checkpoint:

- Golpe interno: `Lealdade <= 10` e `Apoio Politico <= 20`
- Revolta popular: `Apoio Popular <= 10` e `Medo < 50`
- Tirania insustentavel: `Medo >= 90`, `Apoio Popular <= 15` e `Lealdade <= 20`
- Falencia do Estado: `Riqueza <= 5` e `Estabilidade <= 25`
- Derrota militar: `Forca Militar <= 10` durante evento de guerra obrigatorio

Vitoria do jogo completo:

- sobreviver ate o epilogo sem disparar derrota

Vitoria do MVP:

- concluir a sequencia da sala do trono e resolver o mini-arco inicial sem colapso

## 9. Mecanicas Centrais

### 9.1 Interacao com personagem

- o jogador clica no mensageiro quando o prompt aparece;
- o clique so e valido apos o NPC chegar ao ponto de parada;
- o clique trava a navegacao livre e inicia a conversa.

### 9.2 Dialogo

- caixa de dialogo estilo RPG na base da tela;
- nome do falante;
- texto com efeito de digitacao opcional;
- input para avancar;
- bloqueio de avancar antes do texto minimo ser exibido, com opcao de pular animacao.

### 9.3 Escolha

- cada evento oferece de `2 a 4` opcoes;
- toda opcao tem:
  - texto curto de acao;
  - descricao breve opcional;
  - impacto numerico;
  - consequencia narrativa;
  - tags de filosofia politica.

### 9.4 Sistema de eventos

- eventos sao apresentados em ordem dirigida no tutorial;
- apos o tutorial, entram em fila condicionada por estado;
- eventos possuem categoria: politica, economica, militar, social, diplomatica;
- eventos podem ter prerequisites e bloqueios.

### 9.5 Feedback de consequencia

Depois de cada escolha, o jogo mostra:

- variaveis alteradas com `+` e `-`;
- uma frase narrativa de resultado;
- reacao visual da UI;
- audio curto positivo, negativo ou neutro.

### 9.6 Resumo de governo

No fim do MVP, o jogo calcula uma leitura simples do estilo atual:

- conciliador;
- pragmatico;
- autoritario;
- oportunista.

## 10. Personagens Principais

### Alteza

- protagonista controlado pelo jogador
- chamado na escrita sempre de `Alteza` para evitar ramificacao de genero no MVP

### Isabetta, a Mensageira

- primeira NPC do jogo
- postura segura, formal e observadora
- explica as regras do reinado sem soar tutorial artificial

### Cesare, Conselheiro Politico

- defende prudencia, encenacao publica e manipulacao de imagem

### Vittore, General

- favorece disciplina, punicao e prontidao militar

### Marta, Porta-Voz do Povo

- vocaliza demandas materiais, fome, impostos e justica

### Ruggiero, Nobre Influente

- representa a elite cortes e o apoio politico

### Caterina, Embaixadora Estrangeira

- traz a camada diplomatica e o jogo de aliancas

## 11. Cenas e Ambientes

### Cena 1: Bootstrap

- carrega servicos, dados iniciais e abre a cena principal

### Cena 2: Sala do Trono

Conteudo obrigatorio:

- trono central
- porta principal ao fundo
- area de chegada do mensageiro
- guardas decorativos
- pontos de camera
- UI completa

Uso no MVP:

- unica cena jogavel
- tutorial
- sequencia de eventos
- tela de resumo final em overlay

Ambientes futuros:

- Camara do Conselho
- Quarto Real
- Sala de Guerra
- Patio Externo
- Sala de Audiencias

## 12. Interface

Elementos obrigatorios no MVP:

- prompt no canto superior direito: `Clique no mensageiro para conversar`
- painel de variaveis no lado esquerdo
- caixa de dialogo na base
- painel de escolhas no lado direito inferior ou centro inferior
- area de feedback de consequencias acima da caixa de dialogo
- overlay de fim do prototipo

Regras de UX:

- nenhuma informacao critica pode ficar escondida;
- escolhas devem caber sem scroll;
- botao selecionado deve ter estado de hover e click;
- texto precisa ser legivel em `1920x1080` e `1366x768`.

## 13. Estrutura de Progressao

### Capitulo 0: Posse

- introducao ao trono
- mensageira chega
- tutorial de clique, camera e dialogo

### Capitulo 1: Primeiras Tensoes

- impostos
- rumor de conspiracao
- pedido do exercito
- suplica do povo

### Capitulo 2 em diante

- expansao para faccoes, guerra, diplomacia e sucessao

## 14. Finais

Finais do jogo completo:

- Governante Amado
- Governante Temido
- Governante Equilibrado
- Governante Manipulador
- Governante Traido
- Governante Deposto
- Governante Derrotado em Guerra

Finais do MVP:

- Fecho Conciliador
- Fecho Pragmatico
- Fecho Autoritario
- Fecho Instavel

## 15. Escopo Minimo Viavel

Obrigatorio no MVP:

- sala do trono jogavel
- mensageira entrando pela porta e caminhando ate a marca
- prompt de interacao
- clique no NPC
- transicao de camera
- dialogo introdutorio
- uma decisao inicial
- mais `2 a 4` eventos dirigidos
- atualizacao visual de variaveis
- regras basicas de derrota
- resumo final

Fora do MVP:

- livre exploracao do castelo
- combate
- inventario
- voice acting completo
- sistema profundo de reputacao por faccao
- animacoes faciais complexas
- multiplas salas jogaveis
- sistema de save multiplos slots

## 16. Vertical Slice Desejada

Ao fim da primeira vertical slice, deve existir uma experiencia completa de `10 a 15 minutos` com:

- inicio, meio e fim claros;
- ao menos `4` eventos;
- diferenca perceptivel entre governar pelo favor e governar pelo medo;
- resposta do sistema de variaveis;
- uma conclusao curta capaz de demonstrar o conceito do jogo para equipe e stakeholders.
