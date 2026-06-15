# Exemplos de Eventos Jogaveis

Formato adotado:

- dados de design em estrutura pronta para virar `ScriptableObject`
- nomes estaveis
- deltas explicitos
- consequencia narrativa curta

## Evento 01

```yaml
event_id: EVT_001_PROTESTO_PORTOES
chapter: CH_01
title: Protesto nos Portoes
category: social
speaker: Isabetta
summary: Camponeses e artesaos pedem alivio nos tributos.
trigger_conditions:
  - intro_completed == true
blocking_conditions: []
question_text: Como responder ao protesto diante do castelo?
options:
  - option_id: OPT_REDUZIR_IMPOSTOS
    label: Reduzir os impostos
    effects:
      apoio_popular: +15
      riqueza: -10
      apoio_politico: -5
      estabilidade: +5
    consequence: O povo se acalma, mas a corte julga a medida indulgente.
  - option_id: OPT_PROMETER_MELHORIAS
    label: Manter os impostos e prometer melhorias futuras
    effects:
      riqueza: +5
      apoio_popular: -5
      reputacao: +5
      estabilidade: 0
    consequence: A crise recua sem desaparecer.
  - option_id: OPT_REPRIMIR
    label: Enviar soldados para dispersar a multidao
    effects:
      medo: +15
      apoio_popular: -15
      forca_militar: -5
      estabilidade: -5
    consequence: A ordem volta rapido, mas o silencio muda de significado.
  - option_id: OPT_CULPAR_NOBRES
    label: Culpar os nobres pela crise
    effects:
      apoio_popular: +10
      apoio_politico: -15
      reputacao: +5
      lealdade: -5
    consequence: O povo aceita o gesto; a elite percebe a manobra.
```

## Evento 02

```yaml
event_id: EVT_002_SOLDO_ATRASO
chapter: CH_01
title: Soldo em Atraso
category: militar
speaker: Vittore
summary: Parte da guarnicao exige pagamento imediato.
trigger_conditions:
  - event_seen(EVT_001_PROTESTO_PORTOES)
blocking_conditions: []
question_text: O que fazer com os soldados sem soldo?
options:
  - option_id: OPT_PAGAR_AGORA
    label: Pagar o soldo integralmente
    effects:
      riqueza: -15
      forca_militar: +10
      lealdade: +5
    consequence: A tropa se recompoe, mas o cofre sente o golpe.
  - option_id: OPT_ADIAR_COM_PROMESSA
    label: Adiar o pagamento com promessa formal
    effects:
      reputacao: +5
      lealdade: -10
      forca_militar: -5
    consequence: A disciplina se sustenta por cortesia, nao por conviccao.
  - option_id: OPT_PUNIR_LIDERES
    label: Punir os lideres do motim
    effects:
      medo: +10
      lealdade: -10
      apoio_politico: +5
      estabilidade: +5
    consequence: O recado e claro, mas a memoria permanece entre os homens armados.
```

## Evento 03

```yaml
event_id: EVT_003_BANQUETE_DOS_NOBRES
chapter: CH_01
title: Banquete dos Nobres
category: politica
speaker: Ruggiero
summary: A nobreza pede um banquete publico para reafirmar unidade.
trigger_conditions:
  - event_seen(EVT_002_SOLDO_ATRASO)
blocking_conditions: []
question_text: Como lidar com a demanda da elite?
options:
  - option_id: OPT_OFERECER_BANQUETE
    label: Realizar o banquete
    effects:
      apoio_politico: +15
      riqueza: -10
      reputacao: +5
    consequence: A corte exibe coesao, ainda que comprada.
  - option_id: OPT_NEGAR_GASTOS
    label: Negar e defender austeridade
    effects:
      riqueza: +10
      apoio_politico: -10
      apoio_popular: +5
    consequence: O povo aprova a sobriedade; a elite chama isso de afronta.
  - option_id: OPT_BANQUETE_MODESTO
    label: Autorizar uma recepcao modesta
    effects:
      apoio_politico: +5
      riqueza: -5
      reputacao: +5
      estabilidade: +5
    consequence: Ninguem sai plenamente satisfeito, o que talvez seja a melhor saida.
```

## Evento 04

```yaml
event_id: EVT_004_GRAO_DESAPARECIDO
chapter: CH_01
title: Grao Desaparecido
category: economica
speaker: Marta
summary: Parte dos estoques sumiu antes de chegar ao mercado.
trigger_conditions:
  - event_seen(EVT_003_BANQUETE_DOS_NOBRES)
blocking_conditions: []
question_text: Como reagir ao sumico de graos?
options:
  - option_id: OPT_INVESTIGAR
    label: Abrir investigacao formal
    effects:
      reputacao: +10
      estabilidade: +5
      apoio_politico: -5
    consequence: O povo ve diligencia; os favorecidos pela desordem ficam inquietos.
  - option_id: OPT_RACIONAR
    label: Racionar os estoques imediatamente
    effects:
      estabilidade: +10
      apoio_popular: -5
      riqueza: +5
    consequence: A fome recua, mas o ressentimento cresce entre os mais afetados.
  - option_id: OPT_ENCONBRIR
    label: Ocultar o problema e culpar comerciantes
    effects:
      reputacao: -10
      apoio_popular: -5
      apoio_politico: +5
      medo: +5
    consequence: O problema some dos relatorios, nao das ruas.
```

## Evento 05

```yaml
event_id: EVT_005_CARTA_DUCADO
chapter: CH_01
title: Carta do Ducado Vizinho
category: diplomatica
speaker: Caterina
summary: Um ducado oferece apoio militar em troca de concessoes comerciais.
trigger_conditions:
  - event_seen(EVT_004_GRAO_DESAPARECIDO)
blocking_conditions: []
question_text: Como responder a proposta externa?
options:
  - option_id: OPT_ACEITAR_ACORDO
    label: Aceitar o acordo
    effects:
      forca_militar: +10
      riqueza: -5
      apoio_politico: -5
      reputacao: +5
    consequence: O principado parece mais seguro, mas menos soberano.
  - option_id: OPT_NEGOCIAR_MELHOR
    label: Negociar termos melhores
    effects:
      reputacao: +10
      estabilidade: +5
      forca_militar: 0
    consequence: A corte ganha tempo e margem, sem garantia de sucesso.
  - option_id: OPT_RECUSAR
    label: Recusar para preservar autonomia
    effects:
      apoio_politico: +5
      forca_militar: -5
      reputacao: +5
    consequence: O principado retem dignidade, mas permanece mais exposto.
```

## Evento 06

```yaml
event_id: EVT_006_RUMOR_CONSPIRACAO
chapter: CH_01
title: Rumor de Conspiracao
category: conspiracao
speaker: Isabetta
summary: Corre pela ala leste o rumor de que dois nobres discutem sua sucessao prematura.
trigger_conditions:
  - event_seen(EVT_005_CARTA_DUCADO)
blocking_conditions: []
question_text: Como reagir ao rumor?
options:
  - option_id: OPT_CONVOCAR_AUDIENCIA
    label: Convocar os suspeitos a audiencia
    effects:
      apoio_politico: -5
      medo: +5
      reputacao: +10
    consequence: A corte entende que a Alteza nao finge cegueira.
  - option_id: OPT_IGNORAR_E_VIGIAR
    label: Ignorar publicamente e vigiar em segredo
    effects:
      lealdade: +5
      estabilidade: +5
      medo: 0
    consequence: Nada explode hoje, mas a sombra continua em movimento.
  - option_id: OPT_PRENDER_EXEMPLO
    label: Prender um suspeito para dar exemplo
    effects:
      medo: +20
      apoio_politico: -15
      estabilidade: +5
      lealdade: -5
    consequence: A corte cala. O silencio, porem, vira moeda de conspiracao.
```

## Observacoes de Balanceamento

- nenhum evento do MVP deve oferecer opcao claramente superior em todas as frentes;
- o primeiro evento deve ensinar a troca entre `apoio_popular`, `riqueza` e `medo`;
- a sequencia inteira deve permitir pelo menos um caminho conciliador e um caminho autoritario;
- a soma das escolhas deve poder levar a um fim `Conciliador`, `Pragmatico`, `Autoritario` ou `Instavel`.
