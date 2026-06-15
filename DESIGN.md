# Documento de Design — O Príncipe: O Jogo do Poder

## 1. Direção criativa

O jogo deve ser uma experiência 3D narrativa, política e estratégica. A sensação principal deve ser a de estar no centro do poder, onde cada decisão pode fortalecer ou destruir um governo.

O tom do jogo deve ser sério, elegante e levemente sombrio. A experiência deve passar a ideia de que governar é difícil, ambíguo e perigoso.

A inspiração visual deve vir de castelos, principados renascentistas, salões de trono, brasões, pergaminhos, mapas antigos, velas, tecidos nobres e arquitetura medieval.

## 2. Experiência desejada

O jogador deve sentir que está tomando decisões importantes. Mesmo escolhas pequenas devem parecer politicamente relevantes. A interface deve deixar claro que cada ação altera o principado.

O jogo não deve tratar Maquiavel como um personagem caricato, mas sim usar suas ideias como base para um sistema de decisões. O foco é fazer o jogador experimentar dilemas como:

* É melhor ser amado ou temido?
* Vale a pena ser cruel para manter a ordem?
* O povo deve ser agradado ou controlado?
* Os nobres devem ser aliados ou enfraquecidos?
* A aparência de virtude importa mais que a virtude real?
* A estabilidade justifica decisões moralmente questionáveis?

## 3. Design da sala do trono

A sala do trono será o ambiente principal da primeira versão.

Elementos visuais:

* Trono central elevado.
* Tapete vermelho ou vinho levando até o trono.
* Colunas laterais.
* Bandeiras do principado.
* Brasão acima ou atrás do trono.
* Guardas posicionados nas laterais.
* Janelas altas com luz entrando.
* Velas, tochas ou candelabros.
* Piso de pedra.
* Mesa lateral com mapas e documentos.

A sala deve ser grande o suficiente para permitir a entrada do mensageiro e criar uma sensação de autoridade.

## 4. Design da primeira cena

A cena começa com uma câmera aberta mostrando o salão. O mensageiro entra por uma porta distante e caminha em direção ao trono.

Quando ele chega ao ponto definido, aparece uma notificação no canto superior direito:

“Clique no mensageiro para conversar.”

Ao clicar no mensageiro:

* A câmera faz uma transição suave para frente do personagem.
* O controle do jogador fica bloqueado temporariamente.
* A caixa de diálogo aparece na parte inferior da tela.
* O mensageiro inicia a explicação.
* O jogador avança os textos clicando ou pressionando uma tecla.
* Depois surgem as primeiras opções de escolha.

## 5. Design da interface

A interface deve ser elegante, limpa e temática.

### Caixa de diálogo

A caixa de diálogo deve ficar na parte inferior da tela. Pode ter aparência de pergaminho escuro, painel de madeira ou moldura medieval. Deve conter:

* Nome do personagem falando.
* Texto do diálogo.
* Botão ou indicação para avançar.
* Animação leve de digitação.

### Botões de escolha

Os botões devem aparecer após o diálogo. Devem ser grandes, legíveis e bem espaçados.

Cada botão representa uma decisão política. Após escolher, o jogo mostra o impacto da decisão.

Exemplo:

“Reduzir os impostos”

Depois da escolha:

Apoio popular +15
Riqueza -10
Apoio político -5

### Painel de variáveis

O painel de variáveis pode aparecer no lado esquerdo ou superior da tela. Deve mostrar as principais condições do principado:

* Lealdade
* Apoio político
* Apoio popular
* Medo
* Reputação
* Riqueza
* Força militar
* Estabilidade

Cada variável pode ser representada por barra, número ou ícone.

## 6. Paleta visual sugerida

Cores principais:

* Vermelho vinho: poder, nobreza e tensão.
* Dourado envelhecido: realeza e riqueza.
* Marrom escuro: madeira, tradição e seriedade.
* Cinza pedra: castelo e estabilidade.
* Preto suave: drama e contraste.
* Bege pergaminho: textos e documentos.

A interface não deve ser colorida demais. O estilo deve ser sóbrio e político.

## 7. Direção sonora

A trilha sonora deve ser medieval, lenta e tensa. Pode usar instrumentos como cordas, tambores leves, alaúdes ou sons orquestrais discretos.

Sons importantes:

* Passos do mensageiro.
* Eco no salão.
* Som de abertura de diálogo.
* Som de seleção de opção.
* Som de consequência positiva.
* Som de consequência negativa.
* Música de tensão quando o reino estiver instável.

## 8. Sistema de câmera

A câmera deve ter três comportamentos principais:

### Câmera inicial

Mostra a sala do trono de forma ampla e cinematográfica.

### Câmera de interação

Quando o jogador clica no mensageiro, a câmera muda para uma visão frontal do personagem.

### Câmera de decisão

Durante escolhas importantes, a câmera pode focar no príncipe, no mensageiro ou em elementos do salão para aumentar o drama.

## 9. Feedback das decisões

Após cada escolha, o jogador deve receber feedback claro.

Tipos de feedback:

* Alteração numérica das variáveis.
* Pequena frase narrativa explicando a consequência.
* Mudança de expressão ou postura do personagem.
* Efeito sonoro.
* Animação visual nas barras de status.
* Possível mudança futura em eventos.

Exemplo:

“O povo celebra sua decisão, mas os nobres consideram sua atitude um sinal de fraqueza.”

## 10. Sistema de eventos

Os eventos devem ser criados em formato de dados, permitindo fácil expansão.

Cada evento deve conter:

* ID do evento.
* Título.
* Personagem que apresenta o problema.
* Texto inicial.
* Lista de escolhas.
* Efeitos nas variáveis.
* Consequência narrativa.
* Condições para aparecer.
* Próximo evento ou capítulo.

## 11. Exemplo de evento

Título: Protesto nos portões

Texto:
“Meu príncipe, camponeses se reuniram nos portões do castelo. Eles pedem a redução dos impostos e ameaçam bloquear a entrada de mercadorias.”

Escolhas:

1. Reduzir impostos.
   Consequência: O povo comemora, mas os cofres do reino sofrem.
   Efeitos: apoioPopular +15, riqueza -10, apoioPolitico -5.

2. Reprimir o protesto.
   Consequência: A ordem é restaurada, mas o povo passa a temê-lo.
   Efeitos: medo +15, apoioPopular -15, estabilidade -5.

3. Prometer reformas.
   Consequência: O povo aceita esperar, mas sua paciência será limitada.
   Efeitos: reputacao +5, apoioPopular +5, riqueza 0.

4. Culpar os nobres.
   Consequência: O povo se volta contra a elite, mas os nobres começam a conspirar.
   Efeitos: apoioPopular +10, apoioPolitico -15, lealdade -5.

## 12. Tom dos textos

Os textos devem ser formais, políticos e dramáticos, mas fáceis de entender. O jogo não deve usar linguagem acadêmica demais. A ideia é ensinar conceitos de Maquiavel por meio da experiência.

Exemplo de tom:

“Um príncipe que hesita diante da crise ensina seus inimigos a avançar.”

“Ser amado é valioso, mas o amor do povo muda com a fome.”

“O medo mantém a ordem por algum tempo, mas o ódio costuma encontrar aliados.”

## 13. Requisitos técnicos iniciais

O projeto em Unity deve conter:

* Cena principal da sala do trono.
* Sistema de interação com NPC por clique.
* Sistema de câmera.
* Sistema de diálogo.
* Sistema de escolhas.
* Sistema de variáveis.
* Sistema de eventos baseado em ScriptableObjects ou JSON.
* UI responsiva para diferentes resoluções.
* Gerenciador de estado do principado.
* Gerenciador de capítulos.
* Sistema simples de final.
* Código organizado em pastas.

## 14. Estrutura sugerida de pastas Unity

Assets/

* Scenes/
* Scripts/

  * Core/
  * Dialogue/
  * Decisions/
  * Kingdom/
  * Camera/
  * UI/
  * NPC/
  * Events/
* Prefabs/

  * Characters/
  * UI/
  * Environment/
* ScriptableObjects/

  * Events/
  * Characters/
  * Chapters/
* Materials/
* Models/
* Audio/
* Animations/
* Textures/
* Docs/

## 15. Critério de qualidade

O jogo só deve ser considerado pronto quando:

* A primeira cena funcionar do início ao fim.
* O mensageiro entrar corretamente na sala.
* O jogador conseguir clicar no mensageiro.
* A câmera mudar corretamente.
* O diálogo aparecer com boa legibilidade.
* As escolhas alterarem as variáveis.
* As consequências forem exibidas.
* O código estiver organizado.
* O sistema permitir adicionar novos eventos facilmente.
* A experiência estiver compreensível para alguém que nunca leu O Príncipe.
