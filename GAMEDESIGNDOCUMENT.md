# Game Design Document — O Príncipe: O Jogo do Poder

## 1. Visão geral

**Título provisório:** O Príncipe: O Jogo do Poder
**Gênero:** Narrativo, estratégia política, RPG de decisões
**Engine:** Unity 3D
**Plataforma inicial:** PC
**Câmera:** Terceira pessoa ou câmera fixa cinematográfica em cenas de diálogo
**Inspiração principal:** O Príncipe, de Nicolau Maquiavel
**Público-alvo:** Estudantes, jogadores interessados em narrativa, política, escolhas morais e estratégia

O jogo coloca o jogador no papel de um governante que precisa administrar um principado. A experiência será baseada em decisões narrativas que alteram variáveis políticas e sociais. Cada escolha impacta o equilíbrio do reino e pode levar a diferentes consequências, como aumento do apoio popular, perda de lealdade dos nobres, crescimento do medo, fortalecimento militar, revoltas, alianças ou traições.

## 2. Premissa narrativa

O antigo governante morreu ou foi deposto, e o jogador assume o controle do principado em um momento de instabilidade. Nobres disputam influência, o povo está dividido, o exército exige recursos, inimigos externos observam uma chance de invasão e conselheiros tentam manipular o novo príncipe.

O jogador precisa provar que é capaz de governar. Para isso, deverá tomar decisões difíceis, muitas vezes sem uma resposta totalmente correta. Cada decisão revela uma interpretação prática dos ensinamentos de Maquiavel: ser amado, ser temido, agir com virtù, controlar a fortuna, manipular aparências e preservar o poder.

## 3. Objetivo do jogo

O objetivo principal é manter o principado estável e permanecer no poder até o final da campanha.

O jogador perde caso:

* A lealdade caia demais e ocorra traição interna.
* O apoio popular fique muito baixo e aconteça uma revolta.
* A força militar seja insuficiente diante de uma invasão.
* A riqueza do reino acabe e o governo entre em colapso.
* O apoio político dos nobres seja destruído.
* A estabilidade geral chegue a zero.

O jogador vence caso consiga atravessar todos os capítulos mantendo o principado funcional, mesmo que por caminhos diferentes: governante amado, governante temido, governante manipulador, governante equilibrado ou governante tirânico.

## 4. Loop principal

O loop principal do jogo será:

1. O jogador recebe uma situação política, social, militar ou econômica.
2. Um personagem apresenta o problema por meio de diálogo.
3. O jogador escolhe entre diferentes ações.
4. As variáveis do principado são alteradas.
5. Uma consequência curta é apresentada.
6. O reino muda visualmente ou narrativamente.
7. Uma nova situação surge com base no estado atual do principado.

Exemplo:

O mensageiro informa que camponeses estão protestando contra novos impostos.

Escolhas possíveis:

* Reduzir os impostos para acalmar o povo.
* Manter os impostos e usar soldados para controlar a multidão.
* Culpar os nobres pela crise e ganhar apoio popular.
* Ignorar o problema temporariamente.

Cada escolha altera variáveis diferentes.

## 5. Variáveis principais do principado

### Lealdade

Representa o quanto os aliados próximos, guardas, conselheiros e figuras internas confiam no príncipe.

Baixa lealdade pode causar traições, sabotagens ou golpes.

### Apoio político

Representa o apoio dos nobres, conselheiros, senadores, comerciantes influentes e lideranças internas.

Baixo apoio político dificulta reformas e aumenta o risco de conspirações.

### Apoio popular

Representa a opinião do povo sobre o príncipe.

Baixo apoio popular pode gerar revoltas, protestos e instabilidade.

### Medo

Representa o quanto o povo, os nobres e os inimigos temem o príncipe.

Medo alto pode impedir revoltas, mas se for excessivo pode gerar ódio e conspirações.

### Reputação

Representa a imagem pública do príncipe.

Pode ser afetada por vitórias militares, discursos, punições, alianças e decisões morais.

### Riqueza

Representa os recursos financeiros do principado.

Riqueza baixa limita decisões, reduz força militar e aumenta insatisfação.

### Força militar

Representa a capacidade de defesa e ataque do principado.

Força militar baixa deixa o reino vulnerável a invasões e rebeliões.

### Estabilidade

Representa o equilíbrio geral do governo.

É uma variável composta que indica se o principado está em ordem ou entrando em colapso.

## 6. Personagens principais

### O Príncipe ou a Princesa

Personagem controlado pelo jogador. Pode ser customizável ou pré-definido. É o novo governante do principado.

### Mensageiro ou Mensageira

Primeiro personagem do jogo. Introduz o jogador ao sistema de decisões e apresenta os primeiros conflitos. Também pode aparecer ao longo do jogo trazendo notícias urgentes.

### Conselheiro político

Defende estratégias de manipulação, alianças e controle de imagem.

### General

Representa o exército. Sugere ações militares, punições e defesa do território.

### Representante do povo

Traz demandas populares, reclamações e pedidos de justiça.

### Nobre influente

Representa a elite política. Pode apoiar ou conspirar contra o príncipe.

### Embaixador estrangeiro

Apresenta conflitos diplomáticos, ameaças externas e possibilidades de alianças.

## 7. Estrutura da primeira cena

A primeira cena acontece na sala do trono.

O príncipe está diante do trono. O ambiente deve transmitir poder, tensão e início de reinado. O salão pode ter bandeiras, colunas, iluminação dramática, tapetes, brasões e guardas posicionados nas laterais.

A sequência inicial será:

1. A câmera mostra a sala do trono.
2. O mensageiro entra pela porta principal.
3. Ele caminha até a frente do trono.
4. Surge uma instrução no canto superior direito: “Clique no mensageiro para conversar”.
5. O jogador clica no personagem.
6. A câmera muda para um enquadramento frontal do mensageiro.
7. Abre uma caixa de diálogo estilo RPG.
8. O mensageiro explica a situação do reino e o sistema de escolhas.
9. O jogador faz sua primeira decisão.

## 8. Primeira fala sugerida do mensageiro

“Meu príncipe, o trono agora lhe pertence, mas o poder ainda não está seguro. O povo observa suas ações, os nobres testam sua autoridade e os inimigos aguardam qualquer sinal de fraqueza. Cada decisão tomada neste salão poderá fortalecer seu governo ou aproximá-lo da ruína. Governar não será apenas escolher o que parece justo, mas entender o que mantém o principado de pé.”

## 9. Primeira decisão do jogo

Situação: O povo está reunido nos portões do castelo pedindo redução dos impostos.

Opções:

1. Reduzir os impostos para ganhar apoio popular.

   * Apoio popular +15
   * Riqueza -10
   * Apoio político -5

2. Manter os impostos e prometer melhorias futuras.

   * Riqueza +5
   * Apoio popular -5
   * Reputação +5

3. Enviar soldados para dispersar a multidão.

   * Medo +15
   * Apoio popular -15
   * Força militar -5
   * Estabilidade -5

4. Culpar os nobres pela crise.

   * Apoio popular +10
   * Apoio político -15
   * Reputação +5

## 10. Progressão

O jogo pode ser dividido em capítulos:

### Capítulo 1 — A posse do poder

Introduz o jogador ao trono, ao mensageiro, às variáveis e às primeiras decisões.

### Capítulo 2 — O povo e os impostos

Foca no apoio popular, economia e primeiros sinais de insatisfação.

### Capítulo 3 — Os nobres e as conspirações

Foca em apoio político, lealdade e traições internas.

### Capítulo 4 — A ameaça externa

Foca em diplomacia, guerra e força militar.

### Capítulo 5 — A crise do principado

Combina todas as variáveis e testa as consequências acumuladas.

### Capítulo 6 — O destino do príncipe

Final baseado nas escolhas feitas ao longo do jogo.

## 11. Finais possíveis

### Governante amado

Alto apoio popular, boa reputação e estabilidade.

### Governante temido

Alto medo, força militar elevada e controle rígido.

### Governante equilibrado

Variáveis bem distribuídas, sem extremos perigosos.

### Governante traído

Lealdade baixa e apoio político destruído.

### Governante deposto pelo povo

Apoio popular muito baixo e estabilidade em colapso.

### Governante conquistado por inimigos

Força militar insuficiente e diplomacia fracassada.

## 12. Estilo visual

O jogo deve ter estética medieval/renascentista com atmosfera política. O visual deve transmitir poder, tensão e drama. A sala do trono deve ser o principal ambiente inicial, com iluminação quente, sombras fortes, detalhes em dourado, vermelho escuro, madeira, pedra e tecidos nobres.

A interface deve misturar elementos de RPG medieval com clareza moderna. As caixas de diálogo devem parecer pergaminhos ou painéis nobres, mas mantendo boa legibilidade.

## 13. Interface

Elementos principais da interface:

* Caixa de diálogo RPG.
* Botões de escolha.
* Painel de variáveis do principado.
* Indicadores de consequência.
* Notificações no canto superior direito.
* Tela de fim de capítulo.
* Tela de resumo político.
* Menu de pausa.
* Tela de vitória ou derrota.

## 14. Mecânicas principais

* Sistema de interação por clique.
* Sistema de diálogo.
* Sistema de escolhas.
* Sistema de variáveis políticas.
* Sistema de consequências.
* Sistema de capítulos.
* Sistema de finais múltiplos.
* Sistema de eventos condicionais.
* Sistema de câmera cinematográfica.
* Sistema de tutorial narrativo.

## 15. Escopo mínimo viável

Para a primeira versão jogável, o jogo deve conter:

* Uma sala do trono 3D.
* Um personagem mensageiro.
* Movimento do mensageiro até o trono.
* Interação por clique.
* Mudança de câmera ao interagir.
* Caixa de diálogo estilo RPG.
* Primeira sequência de tutorial.
* Pelo menos 5 decisões jogáveis.
* Variáveis funcionando.
* Feedback visual das alterações.
* Uma tela simples de vitória ou derrota.

## 16. Escopo ideal

A versão ideal deve conter:

* Múltiplos personagens políticos.
* Vários capítulos.
* Eventos condicionais.
* Finais diferentes.
* Interface polida.
* Trilha sonora medieval.
* Animações de câmera.
* Ambiente do reino mudando conforme as decisões.
* Sistema de reputação mais avançado.
* Salvamento de progresso.
* Tela de resumo das decisões.
