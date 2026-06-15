## 1. Correções funcionais obrigatórias

Corrija o botão de consultar o mapa/pontuação.

Atualmente, ao clicar no botão de consultar o mapa para verificar a pontuação/status do principado, nada é exibido. Corrija esse comportamento para que, ao clicar no botão, o jogador consiga visualizar claramente a pontuação, status ou variáveis atuais do principado.

O painel deve exibir informações como:

* Lealdade
* Apoio político
* Apoio popular
* Medo
* Reputação
* Riqueza
* Força militar
* Estabilidade

Caso o sistema já exista, corrija a conexão do botão com a UI. Caso não exista, implemente um painel funcional de status do reino com visual medieval.

## 2. Correção da animação inicial

A animação inicial do jogo deve começar de frente para o trono.

Atualmente, a câmera fica levemente de lado, prejudicando a apresentação da cena. Ajuste a câmera, o enquadramento, a posição inicial, o FOV e a transição para que a introdução comece com uma composição mais cinematográfica, centralizada e imponente, mostrando o trono de frente.

A cena inicial deve transmitir autoridade, poder e atmosfera medieval.

## 3. Fluxo de dormir na cama

Corrija e melhore a interação de dormir.

Quando o jogador clicar na cama para dormir, deve acontecer o seguinte fluxo:

1. O jogador interage com a cama.
2. Inicia uma cutscene curta.
3. A tela escurece gradualmente, como uma transição de noite ou passagem de tempo.
4. Aparecem os status/resultados de como o reino ficou após as decisões do dia.
5. O jogo avança para o próximo ciclo ou dia.
6. Em vez de o jogador reaparecer de frente para a cama, ele deve reaparecer de frente para o trono.
7. A animação de retorno deve repetir uma composição semelhante à animação inicial do jogo, com a câmera de frente para o trono.

Esse fluxo deve fazer parecer que o príncipe descansou e voltou ao salão do trono para continuar governando.

## 4. Tela inicial medieval

Crie uma tela de início de jogo com temática medieval.

Antes do gameplay começar, o jogo deve exibir um menu inicial com atmosfera medieval/renascentista, usando cores, tipografia e elementos visuais coerentes com o tema de “O Príncipe”.

A tela inicial deve conter pelo menos:

* Título do jogo.
* Botão “Jogar”.
* Botão “Sair”, se fizer sentido para a build.
* Fundo medieval, podendo usar uma composição com castelo, trono, pergaminho, brasão, mapa antigo ou salão escuro.
* Paleta de cores medieval, com tons como vinho, dourado envelhecido, marrom, pedra, preto suave e bege pergaminho.

Ao clicar em “Jogar”, o jogo deve iniciar o fluxo atual de gameplay, começando pela animação inicial diante do trono.

## 5. Fim de jogo e créditos

Melhore o fluxo de fim de jogo.

Quando o jogo chegar ao fim, deve acontecer uma cutscene de encerramento com créditos.

O fluxo deve ser:

1. O jogo identifica o fim da experiência.
2. Mostra uma cutscene final ou tela narrativa de encerramento.
3. Exibe os créditos do jogo.
4. Após os créditos, retorna automaticamente para a tela inicial.
5. O jogador pode clicar em “Jogar” novamente para reiniciar a experiência.

A tela de fim deve manter a estética medieval e apresentar o encerramento de forma elegante, não abrupta.

## 6. Correção e melhoria do design 3D dos ambientes

Revise completamente o design 3D dos ambientes atuais.

Existem problemas de posicionamento e composição que precisam ser corrigidos:

* A cama do rei está atravessando a parede.
* Existe uma viga do castelo na frente da porta que leva aos quartos do rei.
* Alguns objetos parecem mal posicionados.
* Não está fácil identificar em qual local o jogador está.
* A navegação visual entre sala do trono, quarto e demais áreas não está clara.
* A ambientação ainda não transmite suficientemente um castelo medieval.

Corrija esses problemas ajustando posição, escala, rotação, colisão, composição e organização dos assets.

O jogador deve conseguir entender visualmente onde está, para onde pode ir e qual função cada ambiente possui.

## 7. Melhoria estética medieval dos assets

Melhore a estética geral dos assets do jogo.

Todos os ambientes devem parecer parte de um castelo/principado medieval. Ajuste ou substitua assets quando necessário para deixar a experiência visualmente mais coesa.

Melhore:

* Sala do trono
* Quarto do rei
* Corredores
* Portas
* Paredes
* Vigas
* Iluminação
* Decoração
* Cama
* Trono
* Tapetes
* Bandeiras
* Brasões
* Mesas
* Mapas
* Tochas
* Objetos decorativos

Use uma direção de arte medieval com atmosfera política e dramática. O jogo deve parecer mais sério, bonito e coerente com a proposta de Nicolau Maquiavel.

## 8. Clareza de localização do jogador

Adicione elementos visuais para deixar claro onde o jogador está.

Cada ambiente deve ter identidade própria:

* Sala do trono: trono central, brasões, bandeiras, tapete principal, iluminação imponente.
* Quarto do rei: cama, mesa, velas, baú, objetos pessoais, iluminação mais íntima.
* Corredores: tochas, portas, placas, arcos, pedras, tapeçarias.
* Área de mapa/status: mesa de estratégia, mapa antigo, marcadores, documentos.

Se necessário, adicione placas, ícones discretos, iluminação direcionada ou composições visuais que guiem o jogador.

## 9. Design dos personagens

Crie e aplique uma direção visual para os personagens principais do jogo.

O jogo precisa ter personagens com identidade medieval clara, principalmente:

* Príncipe ou governante
* Mensageiro ou mensageira
* Conselheiro político
* General
* Nobre
* Representante do povo

Para o MVP, priorize pelo menos o príncipe e o mensageiro/mensageira.

Os personagens devem ter aparência coerente com um principado medieval/renascentista. Ajuste roupas, cores, postura, escala, posição e apresentação visual.

Caso não existam modelos ideais disponíveis, use placeholders organizados e visualmente coerentes, mas deixe a estrutura preparada para substituição futura por modelos finais.

## 10. Personagem 2D no balão de fala

Melhore o sistema de diálogo para que, além da caixa de texto, apareça também uma imagem 2D do personagem falando.

Sempre que um personagem falar, a interface deve exibir:

* Nome do personagem.
* Texto da fala.
* Imagem 2D/portrait do personagem.
* Caixa de diálogo temática medieval.
* Botão ou indicação para avançar.

O portrait 2D deve aparecer próximo ao balão ou dentro da UI de diálogo, criando uma sensação mais próxima de RPG/visual novel.

Crie suporte para que cada personagem tenha seu próprio portrait. Para o MVP, implemente pelo menos o portrait do mensageiro/mensageira e do príncipe, se necessário.

## 11. Melhoria geral da UI

Revise toda a UI do jogo para combinar com a temática medieval.

Melhore:

* Caixa de diálogo
* Botões de escolha
* Painel de status do principado
* Menu inicial
* Tela de créditos
* Tela de fim de jogo
* Notificações
* Painel do mapa/pontuação

A UI deve ser legível, bonita e coerente. Use elementos visuais inspirados em pergaminhos, madeira, metal envelhecido, brasões, bordas ornamentadas e cores sóbrias.

Evite UI genérica de protótipo. O jogo precisa parecer mais polido e apresentável.

## 12. Chamada de agentes adicionais

Sempre que necessário, chame ou simule a atuação de agentes especializados adicionais para melhorar o resultado final, como:

* Agente de Level Design, para organizar ambientes, fluxo espacial e composição 3D.
* Agente de Direção de Arte, para melhorar a estética medieval, paleta, iluminação e identidade visual.
* Agente de UI/UX para Jogos, para melhorar menus, caixas de diálogo, painéis e feedback.
* Agente de Narrative Design, para garantir que falas, escolhas e consequências estejam alinhadas com Maquiavel.
* Agente de Technical Artist, para melhorar iluminação, materiais, assets, câmeras e polimento visual.

Mesmo que a implementação seja feita por um único agente, pense e aja como se estivesse coordenando esses especialistas. O objetivo é entregar uma experiência mais bonita, clara e funcional.

## 13. Geração e documentação do design do jogo

Além de implementar, gere ou atualize documentos de design dentro do projeto explicando as decisões aplicadas.

Crie ou atualize arquivos em `docs/` com:

* Direção de arte medieval aplicada.
* Melhorias feitas nos ambientes 3D.
* Padrão visual dos personagens.
* Padrão da UI medieval.
* Fluxo da tela inicial.
* Fluxo de dormir/passagem de tempo.
* Fluxo de fim de jogo e créditos.
* Correções realizadas.
* Pendências futuras.

O projeto deve ficar documentado para que outros agentes ou desenvolvedores consigam continuar a evolução depois.

## 14. Organização técnica

Organize o projeto de forma limpa.

Use ou crie pastas como:

* Assets/Scenes
* Assets/Scripts/Core
* Assets/Scripts/UI
* Assets/Scripts/Dialogue
* Assets/Scripts/Characters
* Assets/Scripts/Camera
* Assets/Scripts/GameFlow
* Assets/Scripts/Kingdom
* Assets/Prefabs/UI
* Assets/Prefabs/Characters
* Assets/Prefabs/Environment
* Assets/Materials
* Assets/Textures
* Assets/Audio
* Assets/Animations
* Assets/ScriptableObjects

Não concentre lógica em scripts gigantes. Separe responsabilidades.

## 15. Sistemas que devem ser revisados ou criados

Revise e implemente, se necessário:

* MainMenuManager
* GameFlowManager
* CreditsManager
* SleepInteractionController
* DayTransitionController
* ThroneIntroCutsceneController
* CameraTransitionController
* DialogueManager
* DialoguePortraitUI
* KingdomStatusPanel
* MapScorePanel
* CharacterData
* UIManager
* SceneTransitionManager
* EndGameManager

## 16. Critérios de aceite

A tarefa só pode ser considerada concluída quando:

* O botão de consultar mapa/pontuação funcionar corretamente.
* A pontuação/status do principado aparecer ao clicar no botão.
* A animação inicial começar de frente para o trono.
* A interação com a cama iniciar uma cutscene de escurecimento.
* Os status do reino aparecerem durante ou após a transição de dormir.
* O jogador reaparecer de frente para o trono, não de frente para a cama.
* Existir uma tela inicial medieval com botão “Jogar”.
* O botão “Jogar” iniciar corretamente o gameplay.
* O fim de jogo exibir cutscene ou tela de encerramento com créditos.
* Após os créditos, o jogo voltar para a tela inicial.
* A cama não atravessar mais a parede.
* A viga não bloquear visualmente a porta do quarto.
* Os ambientes estiverem mais organizados e identificáveis.
* O castelo tiver estética medieval mais clara.
* A sala do trono parecer mais imponente.
* O quarto do rei parecer mais coerente.
* Os personagens principais tiverem direção visual medieval.
* O diálogo exibir portrait 2D do personagem falando.
* A UI tiver estilo medieval e boa legibilidade.
* O projeto estiver organizado.
* Não houver erros no console da Unity.
* A experiência estiver mais bonita, clara, funcional e apresentável.

## 17. Ordem recomendada de execução

Siga esta ordem:

1. Leia os documentos do projeto.
2. Analise a cena atual e identifique os bugs.
3. Corrija os problemas críticos de layout 3D, como cama atravessando parede e viga bloqueando porta.
4. Corrija o botão de mapa/pontuação.
5. Ajuste a câmera inicial de frente para o trono.
6. Implemente ou corrija o fluxo de dormir.
7. Implemente a tela inicial medieval.
8. Implemente o fluxo de fim de jogo e créditos.
9. Melhore a UI medieval.
10. Implemente portraits 2D nos diálogos.
11. Melhore personagens e assets.
12. Revise iluminação, composição e clareza dos ambientes.
13. Atualize a documentação.
14. Teste tudo do início ao fim.
15. Corrija erros finais e valide pelos critérios de aceite.

## 18. Objetivo final

Ao final, o jogo deve deixar de parecer apenas um protótipo solto e passar a parecer uma experiência medieval 3D mais coesa, funcional e apresentável.

O jogador deve entender onde está, conseguir interagir com mapa, cama, trono e diálogos, ver status do principado, iniciar o jogo por uma tela inicial medieval, passar por cutscenes de transição, visualizar personagens nos diálogos e finalizar a experiência com créditos antes de voltar ao menu inicial.

Implemente tudo com qualidade de um Desenvolvedor Unity Sênior, cuidando tanto da parte técnica quanto da estética, da organização e da experiência do jogador.
