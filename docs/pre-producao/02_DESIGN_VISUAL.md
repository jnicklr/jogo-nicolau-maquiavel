# Documento de Design Visual

## 1. Direcao Artistica

Direcao recomendada para o MVP:

- medieval renascentista estilizado;
- semi-realista de baixa a media complexidade;
- foco em leitura clara, atmosfera e composicao;
- compatibilidade com os assets atuais de castelo e trono do repositorio.

Objetivo da arte:

- comunicar poder, formalidade, risco e vigilancia;
- evitar fantasia heroica colorida demais;
- fazer o jogador sentir que cada fala e uma audiencia de Estado.

Palavras-guia:

- solene
- austero
- politico
- tenso
- nobre
- fragil sob a superficie

## 2. Experiencia Desejada

O jogador deve sentir:

- que esta sob observacao constante;
- que o trono oferece autoridade, mas nao seguranca;
- que o reino parece belo, porem vulneravel;
- que cada clique ativa um ritual de governo.

## 3. Sala do Trono

### Layout funcional do MVP

Obrigatorio na composicao:

- trono central elevado em um estrado de 2 ou 3 degraus;
- tapete principal em linha reta conectando porta e trono;
- porta principal ao fundo, eixo central;
- area de parada da mensageira a cerca de 4 a 6 metros do trono;
- dois guardas decorativos laterais;
- tochas, velas ou braseiros nas laterais;
- bandeiras ou estandartes atras do trono;
- mesa lateral com mapas, pergaminhos e selo real.

### Zonas visuais

- Zona A: porta e entrada da mensageira
- Zona B: corredor do tapete
- Zona C: zona de audiencia, onde o NPC para
- Zona D: trono e brasao, onde o poder visual se concentra

### Direcao de blocking

- o jogador nao precisa caminhar no MVP;
- o espaco deve parecer grande, mesmo com jogabilidade parada;
- a entrada do NPC deve ser legivel de imediato, sem obstrucao visual.

## 4. Personagens

### Alteza

Look:

- silhueta limpa;
- manto escuro com detalhes dourados;
- postura contida;
- sem armadura pesada no MVP;
- personagem visto mais como centro simbolico do quadro do que como avatar de acao.

### Isabetta, a Mensageira

Look:

- roupa funcional de corte, sem luxo excessivo;
- tons neutros com detalhe na cor do principado;
- objeto visual distintivo: pergaminho, pasta de couro ou selo real.

Leitura desejada:

- pessoa confiavel, mas nao completamente transparente;
- traz informacao, nao conforto.

### Guardas

Look:

- armaduras simples ou uniformes de guarnicao;
- ficam estaticos no MVP;
- reforcam hierarquia e vigilancia.

## 5. Interface

## 5.1 Estilo geral

- molduras inspiradas em madeira escura, bronze gasto e pergaminho;
- cantos discretamente ornamentados;
- elementos com textura, mas sem sacrificar legibilidade;
- iconografia simples para variaveis.

## 5.2 Caixa de dialogo

Posicionamento:

- base da tela, largura de 70 a 80 por cento

Obrigatorio:

- nome do personagem
- texto
- indicador de avancar
- opcional: retrato estilizado

Regras:

- texto branco quente ou bege claro;
- fundo escuro semitransparente com moldura;
- nao usar tipografia fina demais.

## 5.3 Painel de variaveis

Posicionamento:

- lateral esquerda

Formato:

- lista vertical de barras ou numeros com icones

Variaveis exibidas:

- Lealdade
- Apoio Politico
- Apoio Popular
- Medo
- Reputacao
- Riqueza
- Forca Militar
- Estabilidade

## 5.4 Prompt de interacao

Posicionamento:

- canto superior direito

Visual:

- pequeno painel escuro com borda dourada
- icone de cursor ou selo

Texto padrao:

- `Clique no mensageiro para conversar`

## 5.5 Botoes de escolha

Visual:

- cartoes ou botoes largos
- estado neutro, hover, selecionado e desabilitado

Cores:

- neutro em pergaminho escuro
- hover com brilho dourado sutil
- selecionado com realce vinho

## 6. Paleta de Cores

Paleta principal:

| Uso | Cor | Hex |
| --- | --- | --- |
| Vinho real | vermelho escuro | `#5E1F2A` |
| Ouro envelhecido | dourado fosco | `#B08D57` |
| Madeira escura | marrom profundo | `#3A2A21` |
| Pedra fria | cinza pedra | `#5D646B` |
| Pergaminho | bege claro | `#D9C6A3` |
| Sombra | preto suave | `#161417` |
| Luz de vela | ambar quente | `#E5B96B` |

Regra de uso:

- fundo sempre escuro;
- texto sempre com contraste alto;
- cor de alerta negativa em vermelho opaco;
- cor de feedback positivo em verde dessaturado, usado com parcimonia.

## 7. Iluminacao e Atmosfera

Iluminacao desejada:

- key light quente sobre trono e area de audiencia;
- preenchimento frio leve vindo de janelas laterais;
- contraste medio-alto;
- sombras visiveis para criar drama.

Atmosfera:

- o salao deve parecer vivo, mas silencioso;
- o espaco precisa sugerir autoridade e incomodo ao mesmo tempo.

## 8. Camera

### Camera 1: abertura

- plano aberto do salao
- foco em escala e eixo porta-trono

### Camera 2: aproximacao da mensageira

- pode ser a mesma camera inicial acompanhando a caminhada com leve pan, ou uma segunda camera fixa

### Camera 3: interacao frontal

- enquadramento medio da mensageira
- ligeira presenca do trono desfocado ao fundo ou fora de quadro

### Camera 4: escolha

- manter camera frontal ou alternar para plano de dois, se o custo de implementacao permitir

Regras:

- transicao com blend suave de `0.6` a `1.2` segundos;
- nenhuma camera deve cruzar geometria;
- o corte nunca deve desorientar o jogador.

## 9. Audio e Som

### Trilha

- instrumental medieval/renascentista discreta
- andamento lento
- baixa competicao com texto

### Sons obrigatorios do MVP

- passos da mensageira
- ambiente de salao com reverb leve
- som de abrir dialogo
- som de avancar texto
- som de hover em escolhas
- som de confirmar escolha
- sting positivo
- sting negativo
- sting critico para derrota ou risco alto

## 10. Feedback Visual

Depois de cada escolha:

- variaveis afetadas piscam por `0.4` a `0.8` segundos;
- numero sobe ou desce ao lado da barra;
- frase de consequencia aparece acima do dialogo;
- botoes de escolha desaparecem para evitar duplo clique;
- opcional: leve shake ou pulso de camera em decisoes agressivas.

## 11. UI Motion

Animacoes recomendadas:

- fade e slide curto no prompt;
- digitacao no dialogo;
- scale-up leve no hover dos botoes;
- pulso nas barras alteradas;
- overlay final com fade escuro e brasao do principado.

Evitar:

- animacoes longas;
- particulas exageradas na UI;
- poluicao visual moderna demais.

## 12. Referencias de Implementacao no Estado Atual

A direcao visual deve aproveitar o que ja existe no repositorio:

- `castleDemo.unity` como referencia de blocking e composicao;
- `Throne.fbx` como asset de destaque;
- tochas e particulas do pacote de castelo para atmosfera;
- modularidade do castelo para adaptar o salao.

## 13. Entrega Visual Minima do MVP

Uma entrega visual do MVP so pode ser considerada suficiente quando houver:

- um trono reconhecivel como centro da cena;
- uma entrada legivel da mensageira;
- UI tematica e legivel;
- feedback visivel nas escolhas;
- camera clara no tutorial e no dialogo;
- atmosfera coerente com um jogo politico, nao com um showroom generico de castelo.

