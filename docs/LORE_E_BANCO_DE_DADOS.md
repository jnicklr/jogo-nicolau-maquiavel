# O Príncipe de Valdorno — Lore e Banco de Dados Completo

> Documento de referência do conteúdo jogável. Todos os dados abaixo existem como
> ScriptableObjects em `Assets/Data/` (gerados/atualizados por `Tools > Build Throne Room`)
> e podem ser editados pelo Inspector sem tocar em código.

---

## 1. Lore

### O Principado de Valdorno

Valdorno é um principado de vale: um corredor fértil espremido entre montanhas ao
norte e o mar ao sul, vivendo do grão que planta e do porto de **Sal Maggiore**, por
onde passa o sal e o comércio de três reinos. Quem controla o vale controla a estrada;
quem controla a estrada cobra de todos que passam. Por isso Valdorno é rico — e por
isso nunca dorme em paz.

O **velho príncipe** governou por trinta anos com uma mistura de dívidas e teimosia.
Morreu de febre em três dias, sem herdeiro direto claro, deixando: soldos atrasados,
celeiros mal vigiados, nobres acostumados a governar nas lacunas e um vizinho — o
**Ducado de Morvano** — que conta lanças na fronteira como quem conta moedas.

**Você é a nova Alteza.** A sucessão foi rápida demais para ser limpa e recente demais
para ser segura. A coroa está na sua cabeça; o reino ainda decide se ela fica.

### Os três dias

A campanha cobre os **três primeiros dias do novo governo** — os dias em que, como
escreveu o florentino, tudo se decide: *os homens ofendem ou pelo medo ou pelo ódio*,
e um príncipe novo não teve tempo de inspirar nenhum dos dois.

- **Dia 1 — O Primeiro Teste**: o reino apresenta suas feridas abertas (povo, exército, nobreza, economia).
- **Dia 2 — A Corda Esticada**: as primeiras decisões geram reações; vizinhos e conspiradores se mexem.
- **Dia 3 — O Preço da Coroa**: as contas chegam todas juntas — e o Decreto da Coroa define que governo nasceu.

Ao fim de cada dia, a Alteza dorme; o **cronista da corte** registra as decisões e o
reino responde. Ao fim do terceiro dia, as crônicas escolhem o título do capítulo —
ou seja, o **final**.

### As quatro filosofias de governo (GDD)

| Filosofia | Aposta | Risco |
|---|---|---|
| **Governo do Favor** | Apoio popular | Fragiliza cofres e elite |
| **Governo do Medo** | Ordem e disciplina | Ódio acumulado |
| **Governo da Aparência** | Reputação e discurso | Desmascarado na crise |
| **Governo do Cálculo Frio** | Estabilidade e utilidade | Perda de lealdade e humanidade |

---

## 2. Personagens (`Assets/Data/Characters/`)

| ID | Nome | Papel | Cor da cápsula |
|---|---|---|---|
| CHAR_ISABETTA | **Isabetta** | Mensageira e olhos do trono. Serviu ao velho príncipe; testa — e protege — o novo. | Vinho |
| CHAR_VITTORE | **Vittore** | General da guarnição. Direto como uma lança; leal a quem paga e respeita os soldados. | Aço |
| CHAR_RUGGIERO | **Ruggiero** | Nobre influente, porta-voz das grandes casas. Sorri com os dentes, calcula com os olhos. | Púrpura |
| CHAR_MARTA | **Marta** | Porta-voz do povo: mercados, fornos e filas. Diz as verdades que a corte evita. | Terra |
| CHAR_CATERINA | **Caterina** | Embaixadora do Ducado de Morvano. Cortês, precisa e perigosa na mesma frase. | Verde-mar |
| CHAR_CESARE | **Cesare** | Conselheiro do antigo regime. Guarda segredos como outros guardam ouro — e cobra como banco. | Verde-escuro |

---

## 3. Variáveis do principado

Valores iniciais (escala 0–100, clamp automático):

| Variável | Inicial | | Variável | Inicial |
|---|---|---|---|---|
| Lealdade | 55 | | Reputação | 50 |
| Apoio Político | 50 | | Riqueza | 50 |
| Apoio Popular | 45 | | Força Militar | 45 |
| Medo | 30 | | Estabilidade | 60 |

Os pontos **não ficam mais fixos na tela**: são consultados na **mesa de planejamento**
(sala ao sul do corredor leste). As consequências do dia aparecem ao **dormir** (quarto
ao norte do corredor).

---

## 4. Eventos (`Assets/Data/Events/`)

Legenda: AP = Apoio Popular · APo = Apoio Político · L = Lealdade · M = Medo ·
R = Reputação · Ri = Riqueza · FM = Força Militar · E = Estabilidade

### Dia 1 — O Primeiro Teste

**EVT_001 · Protesto nos Portões** (Isabetta)
Camponeses exigem redução de impostos nos portões do castelo.

| Escolha | Efeitos | Consequência |
|---|---|---|
| Reduzir os impostos | AP +15, Ri −10, APo −5 | O povo comemora; os nobres enxergam fraqueza. |
| Manter e prometer melhorias | Ri +5, AP −5, R +5 | Evita a crise; o povo aguardará resultados. |
| Enviar soldados | M +15, AP −15, FM −5, E −5 | A multidão se dispersa; o silêncio carrega medo. |
| Culpar os nobres | AP +10, APo −15, R +5 | A raiva vira contra a elite; os nobres conspiram. |

**EVT_002 · O Soldo Atrasado** (Vittore)
A guarnição está com o soldo dois meses atrasado — dívida herdada do velho príncipe.

| Escolha | Efeitos |
|---|---|
| Pagar integral imediatamente | Ri −15, FM +10, L +10 |
| Pagar metade, resto após a colheita | Ri −5, FM +5, L −5 |
| Exigir paciência, sem pagar | Ri +5, L −10, FM −10, M +5 |
| Pagar com terras confiscadas de um nobre | FM +10, APo −10, M +5 |

**EVT_003 · O Banquete dos Nobres** (Ruggiero)
As grandes casas pedem um banquete de coroação — para medir a mesa e o medo do trono.

| Escolha | Efeitos |
|---|---|
| Banquete suntuoso | APo +15, Ri −10, AP −5 |
| Recusar com elegância (luto) | R +5, APo −10 |
| Banquete modesto aberto ao povo | AP +10, APo −5, Ri −5 |
| Aceitar, mas as casas pagam | Ri +5, APo −5, R +5 |

**EVT_004 · O Grão Desaparecido** (Marta)
Os estoques do celeiro público sumiram antes da feira. Alguém lucra com a fome que vem.

| Escolha | Efeitos |
|---|---|
| Investigação pública e punição | R +10, AP +5, APo −5, E −5 |
| Comprar grão de emergência | Ri −15, AP +10, E +5 |
| Racionar sob guarda militar | M +10, AP −10, E +5 |
| Declarar exagero e nada fazer | Ri +5, AP −10, E −5, R −5 |

### Dia 2 — A Corda Esticada

**EVT_005 · A Carta do Ducado** (Caterina)
Morvano oferece mil lanças em troca do porto de Sal Maggiore — e de gratidão.

| Escolha | Efeitos |
|---|---|
| Aceitar e ceder o porto | FM +15, Ri +5, R −10, E −5 |
| Recusar com cortesia firme | R +10, FM −5, APo +5 |
| Negociar rotas comerciais (sem porto) | E +5, Ri −5, R +5, FM +5 |
| Fingir interesse e sondar | E +5, R −5 |

**EVT_006 · Rumor de Conspiração** (Isabetta) — *substituível por EVT_V01*
Dois senhores falam em "sucessão prematura" atrás de portas fechadas.

| Escolha | Efeitos |
|---|---|
| Prender sem julgamento | M +15, APo −10, E +5, L +5 |
| Vigiar em silêncio | L +5, E +5, M +5 |
| Confronto público + juramento | R +5, APo −10, M +5, L −5 |
| Ignorar | E −10, L −10 |

**EVT_007 · O Julgamento do Capitão** (Vittore)
O capitão Druso, herói da fronteira, saqueou uma aldeia sob sua proteção.

| Escolha | Efeitos |
|---|---|
| Forca diante da aldeia | AP +10, M +10, FM −10, L −5 |
| Degradar e reconstruir a aldeia | R +10, AP +5, FM −5 |
| Absolver (a fronteira precisa de heróis) | FM +10, L +10, AP −15, R −10 |
| Exílio secreto + indenização | Ri −10, E +5, R −5, FM +5 |

**EVT_008 · O Dízimo do Templo** (Ruggiero) — *substituível por EVT_V02*
O Templo da Chama (um quinto do vale) quer isenção perpétua de impostos.

| Escolha | Efeitos |
|---|---|
| Conceder + bênção pública | APo +5, AP +10, Ri −10 |
| Negar: o Templo é terra como qualquer outra | Ri +10, AP −10, E −5, R +5 |
| Isenção parcial em troca de caridade | AP +10, Ri −5, R +5 |
| Adiar e auditar discretamente | M +5, E +5, R −5 |

### Dia 3 — O Preço da Coroa

**EVT_009 · O Ultimato do Ducado** (Caterina)
Cinco mil homens a dois dias de marcha: vassalagem ou "visita".

| Escolha | Efeitos |
|---|---|
| Mobilizar o exército | Ri −15, M +10, FM +5, L +5, E −5 |
| Aceitar a vassalagem | E +10, R −15, APo −10, AP +5 |
| Propor casamento dinástico | APo +10, R +5, E +5, AP −5 |
| Subornar os generais do Ducado | Ri −15, M +5, E +5, R −5 |

**EVT_010 · A Marcha da Fome** (Marta) — *substituível por EVT_V04*
Mil estômagos vazios marcham das aldeias do sul para os portões.

| Escolha | Efeitos |
|---|---|
| Celeiros abertos e sopa nos pátios | AP +15, Ri −15, E +5 |
| Distribuir terras dos conspiradores | AP +10, APo −15, L −5, E +5 |
| Portões fechados e arqueiros | M +15, AP −15, E −10 |
| Trabalho nas muralhas por comida | Ri −5, AP +5, FM +5, E +5 |

**EVT_011 · O Preço da Lealdade** (Cesare) — *substituível por EVT_V03*
O conselheiro do antigo regime guarda uma carta sua — e quer ser chanceler.

| Escolha | Efeitos |
|---|---|
| Nomeá-lo chanceler | APo +10, L +5, R −5, E +5 |
| Recusar e expor a chantagem | R +10, APo −10, L −5, E −5 |
| Fazê-lo desaparecer | M +10, L +5, E −5, R −5 |
| Comprar o silêncio com ouro | Ri −10, E +5, L −5 |

**EVT_012 · A Hora do Decreto** (Isabetta)
O decreto que diz ao reino quem é o novo governante — as quatro filosofias do GDD.

| Escolha | Efeitos |
|---|---|
| Decreto do Povo | AP +15, APo −10, Ri −5 |
| Decreto da Ordem | M +15, E +10, AP −10 |
| Decreto da Glória | R +15, Ri −10, E −5 |
| Decreto do Equilíbrio | E +10, APo +5, AP +5, L +5, R −5 |

### Variantes condicionais

Substituem o evento principal do slot quando a condição vale no momento da audiência:

| Variante | Condição | Substitui | Tema |
|---|---|---|---|
| **EVT_V01 · Sussurros de Medo** (Isabetta) | Medo ≥ 60 | EVT_006 (dia 2) | O reino silenciou; o medo governa mal um reino vazio. Opções: anistia (M −15, AP +10, E −5) · manter o punho (M +10, AP −10, E +5) · espetáculo de clemência (M −5, R +10, AP +5) |
| **EVT_V02 · Cofres Vazios** (Ruggiero) | Riqueza ≤ 25 | EVT_008 (dia 2) | O tesouro raso atrai abutres. Opções: empréstimo das casas (Ri +15, APo +5, L −5, E −5) · vender títulos (Ri +15, APo −10, R −5) · imposto de guerra sem guerra (Ri +10, AP −10, M +5, R −5) · cortar a própria corte (Ri +5, R +10, APo −5) |
| **EVT_V03 · Generais Inquietos** (Vittore) | Lealdade ≤ 30 | EVT_011 (dia 3) | Oficiais jantam sem convidar o general. Opções: dobrar soldo (Ri −15, L +15, FM +5) · prender os cabeças (M +10, FM −10, L +5, E −5) · dormir nos quartéis (L +10, R +5, FM +5) · promover sargentos fiéis (L +5, FM −5, M +5, APo −5) |
| **EVT_V04 · O Favorito do Povo** (Ruggiero) | Apoio Popular ≥ 70 | EVT_010 (dia 3) | A praça canta seu nome; as casas fazem contas. Opções: tranquilizar as casas (APo +10, AP −5, Ri −5) · usar o povo como aviso (AP +5, APo −15, M +5) · festa do principado (E +5, AP +5, APo +5, Ri −10) |

---

## 5. Finais (`Assets/Data/Endings/`)

### Derrota imediata (verificada após cada escolha)

| Final | Condição |
|---|---|
| **Colapso do Estado** | Estabilidade = 0 |

### Derrotas de checkpoint (verificadas ao dormir)

| Final | Condição |
|---|---|
| **Golpe no Escuro** | Lealdade ≤ 10 **e** Apoio Político ≤ 20 |
| **A Praça em Chamas** | Apoio Popular ≤ 10 **e** Medo < 50 |
| **Tirano Sem Trono** | Medo ≥ 90 **e** Apoio Popular ≤ 15 **e** Lealdade ≤ 20 |
| **Coroa de Dívidas** | Riqueza ≤ 5 **e** Estabilidade ≤ 25 |

### Finais de campanha (após o 3º dia, avaliados em ordem de prioridade)

| Prioridade | Final | Condição |
|---|---|---|
| 20 | **O Príncipe de Maquiavel** *(especial)* | Estabilidade ≥ 70, Reputação ≥ 60, Medo 40–70, Apoio Popular ≥ 40 |
| 30 | **O Bem-Amado** (Governo do Favor) | Apoio Popular ≥ 65 e Medo ≤ 40 |
| 31 | **A Paz do Medo** (Governo do Medo) | Medo ≥ 65 |
| 32 | **O Equilibrista** (Cálculo Frio) | Estabilidade ≥ 55 |
| 99 | **Um Trono de Vidro** *(fallback)* | Sempre elegível |

---

## 6. Loop de jogo

1. **Dia começa** (banner). Dia 1: intro cinematográfica com Isabetta (clique no mensageiro).
   Dias 2–3: a Alteza acorda no quarto.
2. **4 audiências por dia**: o NPC entra pela porta principal, espera diante do trono;
   aproxime-se e pressione **E** (ou clique). Diálogo → escolha → consequência → o NPC sai.
3. Entre audiências, **explore o castelo** (WASD + mouse): corredor a leste do salão,
   **quarto** (norte) e **sala de planejamento** (sul, com a mesa que mostra as variáveis).
4. Após a 4ª audiência: **vá dormir**. O resumo do dia mostra as consequências e os deltas.
5. Ao dormir, derrotas de checkpoint são avaliadas; após o 3º dia, o **final** é decidido.

## 7. Como expandir sem código

- **Novo evento**: `Create > Kingdom > Event Definition`, preencher falas/escolhas/efeitos,
  e arrastá-lo para um slot em um `DayDefinition` (como principal ou variante com condições).
- **Novo dia**: `Create > Kingdom > Day Definition` + adicioná-lo ao `Campaign.asset`.
- **Novo final**: `Create > Kingdom > Ending Definition` + adicioná-lo ao `Campaign.asset`
  (prioridade menor = avaliado antes; `isFallback` marca o final padrão).
- **Novo personagem**: `Create > Kingdom > Character Definition` (nome + cor da cápsula).

> Atenção: `Tools > Build Throne Room` **sobrescreve o conteúdo** dos assets gerados
> (EVT_001–012, V01–V04, dias, finais, personagens, campanha) com os valores deste
> documento. Eventos/dias/finais novos criados por você não são tocados.
