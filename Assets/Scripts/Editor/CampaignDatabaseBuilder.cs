using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using ThePrince.Dialogue;
using ThePrince.Endings;
using ThePrince.Events;
using ThePrince.Kingdom;

namespace ThePrince.EditorTools
{
    /// <summary>
    /// Cria/atualiza todo o banco de dados da campanha "O DILEMA DO PRÍNCIPE":
    /// 6 personagens, 16 eventos (12 principais + 4 variantes condicionais),
    /// 3 dias e 10 finais. Idempotente: rodar de novo atualiza os assets in-place.
    /// A lore completa está documentada em docs/LORE_E_BANCO_DE_DADOS.md.
    /// </summary>
    internal static class CampaignDatabaseBuilder
    {
        private const string EventsRoot = "Assets/Data/Events/";
        private const string DaysRoot = "Assets/Data/Days/";
        private const string EndingsRoot = "Assets/Data/Endings/";
        private const string CharactersRoot = "Assets/Data/Characters/";
        private const string CampaignPath = "Assets/Data/Campaign.asset";

        /// <summary>displayName → personagem, para resolver o falante (e o retrato) de cada fala.</summary>
        private static readonly Dictionary<string, CharacterDefinitionSO> CharactersByName =
            new Dictionary<string, CharacterDefinitionSO>();

        internal static CampaignDefinitionSO BuildDatabase()
        {
            CharactersByName.Clear();
            BuilderUtils.EnsureFolder("Assets/Data");
            BuilderUtils.EnsureFolder("Assets/Data/Events");
            BuilderUtils.EnsureFolder("Assets/Data/Days");
            BuilderUtils.EnsureFolder("Assets/Data/Endings");
            BuilderUtils.EnsureFolder("Assets/Data/Characters");

            // ----------------------------------------------------------------
            // Personagens
            // ----------------------------------------------------------------

            CharacterDefinitionSO isabetta = Character("CHAR_ISABETTA", "Isabetta",
                "Mensageira e olhos do trono. Serviu ao velho príncipe; agora testa — e protege — o novo.",
                new Color(0.369f, 0.122f, 0.165f), CharacterGender.Female);

            CharacterDefinitionSO vittore = Character("CHAR_VITTORE", "Vittore",
                "General da guarnição. Direto como uma lança; leal a quem paga e respeita os soldados.",
                new Color(0.35f, 0.40f, 0.48f), CharacterGender.Male);

            CharacterDefinitionSO ruggiero = Character("CHAR_RUGGIERO", "Ruggiero",
                "Nobre influente e porta-voz das grandes casas. Sorri com os dentes, calcula com os olhos.",
                new Color(0.42f, 0.26f, 0.48f), CharacterGender.Male);

            CharacterDefinitionSO marta = Character("CHAR_MARTA", "Marta",
                "Porta-voz do povo: mercados, fornos e filas. Diz as verdades que a corte prefere não ouvir.",
                new Color(0.55f, 0.42f, 0.26f), CharacterGender.Female);

            CharacterDefinitionSO caterina = Character("CHAR_CATERINA", "Caterina",
                "Embaixadora do Ducado de Morvano. Cortês, precisa e perigosa na mesma frase.",
                new Color(0.20f, 0.45f, 0.45f), CharacterGender.Female);

            CharacterDefinitionSO cesare = Character("CHAR_CESARE", "Cesare",
                "Conselheiro do antigo regime. Guarda segredos como outros guardam ouro — e cobra como banco.",
                new Color(0.22f, 0.38f, 0.25f), CharacterGender.Male);

            // ----------------------------------------------------------------
            // Dia 1 — O Primeiro Teste
            // ----------------------------------------------------------------

            EventDefinitionSO evt001 = Event("EVT_001_ProtestoNosPortoes", "EVT_001_PROTESTO_PORTOES",
                "Protesto nos Portões", isabetta,
                new[]
                {
                    Line("Isabetta", "Minha Alteza, o trono já está ocupado, mas o reino ainda não está convencido."),
                    Line("Isabetta", "Os nobres observam seu primeiro gesto. O povo calcula o custo de obedecer. E os inimigos esperam pelo menor sinal de hesitação."),
                    Line("Isabetta", "A partir de hoje, cada ordem dada neste salão fortalecerá sua coroa ou abrirá uma fenda sob seus pés."),
                    Line("Isabetta", "Nem sempre será possível ser justo e permanecer seguro. Nem sempre será seguro parecer cruel."),
                    Line("Isabetta", "Governar é escolher quem será protegido, quem será contido e qual perda o Estado pode suportar."),
                    Line("Isabetta", "Se está pronto, Alteza, o reino já apresenta seu primeiro teste."),
                    Line("Isabetta", "Meu príncipe, camponeses se reuniram nos portões do castelo. Eles pedem a redução dos impostos e ameaçam bloquear a entrada de mercadorias.")
                },
                "Como responder ao protesto diante dos portões?",
                new[]
                {
                    Choice("EVT_001_A", "Reduzir os impostos.",
                        "O povo comemora sua decisão, mas os nobres enxergam fraqueza em sua generosidade.",
                        Effect(KingdomVariable.PopularSupport, 15), Effect(KingdomVariable.Wealth, -10), Effect(KingdomVariable.PoliticalSupport, -5)),
                    Choice("EVT_001_B", "Manter os impostos e prometer melhorias.",
                        "Sua promessa evita uma crise imediata, mas o povo aguardará resultados concretos.",
                        Effect(KingdomVariable.Wealth, 5), Effect(KingdomVariable.PopularSupport, -5), Effect(KingdomVariable.Reputation, 5)),
                    Choice("EVT_001_C", "Enviar soldados para dispersar o protesto.",
                        "A multidão se dispersa, mas o silêncio nas ruas carrega medo e ressentimento.",
                        Effect(KingdomVariable.Fear, 15), Effect(KingdomVariable.PopularSupport, -15), Effect(KingdomVariable.MilitaryStrength, -5), Effect(KingdomVariable.Stability, -5)),
                    Choice("EVT_001_D", "Culpar os nobres pela crise.",
                        "O povo volta sua raiva contra a elite, mas os nobres começam a discutir sua queda em segredo.",
                        Effect(KingdomVariable.PopularSupport, 10), Effect(KingdomVariable.PoliticalSupport, -15), Effect(KingdomVariable.Reputation, 5))
                });

            EventDefinitionSO evt002 = Event("EVT_002_SoldoAtrasado", "EVT_002_SOLDO_ATRASADO",
                "O Soldo Atrasado", vittore,
                new[]
                {
                    Line("Vittore", "Alteza, sou Vittore, comandante da guarnição. Falarei sem rodeios, como convém a um soldado."),
                    Line("Vittore", "O soldo dos homens atrasou dois meses. O antigo príncipe morreu devendo, e a dívida agora veste a sua coroa."),
                    Line("Vittore", "Soldado sem paga é lâmina solta. Eu seguro os homens por respeito — mas respeito não enche o prato.")
                },
                "Como tratar a dívida com a guarnição?",
                new[]
                {
                    Choice("EVT_002_A", "Pagar o soldo integral imediatamente.",
                        "Os cofres gemem, mas as lanças se firmam. Vittore inclina a cabeça: o exército lembra de quem paga.",
                        Effect(KingdomVariable.Wealth, -15), Effect(KingdomVariable.MilitaryStrength, 10), Effect(KingdomVariable.Loyalty, 10)),
                    Choice("EVT_002_B", "Pagar metade agora e o resto após a colheita.",
                        "Os homens aceitam a metade com um silêncio que não é gratidão. A outra metade virou promessa — e promessas vencem.",
                        Effect(KingdomVariable.Wealth, -5), Effect(KingdomVariable.MilitaryStrength, 5), Effect(KingdomVariable.Loyalty, -5)),
                    Choice("EVT_002_C", "Exigir paciência em nome da coroa, sem pagar nada.",
                        "Os quartéis obedecem, mas à noite os dados rolam — e os murmúrios também.",
                        Effect(KingdomVariable.Wealth, 5), Effect(KingdomVariable.Loyalty, -10), Effect(KingdomVariable.MilitaryStrength, -10), Effect(KingdomVariable.Fear, 5)),
                    Choice("EVT_002_D", "Pagar com terras confiscadas de um nobre devedor.",
                        "Os soldados celebram seus novos campos. Nos salões, os nobres aprendem que suas escrituras valem menos que a sua assinatura.",
                        Effect(KingdomVariable.MilitaryStrength, 10), Effect(KingdomVariable.PoliticalSupport, -10), Effect(KingdomVariable.Fear, 5))
                });

            EventDefinitionSO evt003 = Event("EVT_003_BanqueteDosNobres", "EVT_003_BANQUETE_DOS_NOBRES",
                "O Banquete dos Nobres", ruggiero,
                new[]
                {
                    Line("Ruggiero", "Alteza. Ruggiero, à vossa disposição — como sempre estive à disposição de quem senta nesse trono."),
                    Line("Ruggiero", "As grandes casas desejam um banquete de coroação. Dizem que é para celebrar a união do principado."),
                    Line("Ruggiero", "Entre nós: é para medir o tamanho da sua mesa. E do seu medo.")
                },
                "Haverá banquete de coroação?",
                new[]
                {
                    Choice("EVT_003_A", "Oferecer um banquete suntuoso às grandes casas.",
                        "O vinho sela alianças e o ouro escorre. Lá fora, o povo conta os bois que entraram pelos portões.",
                        Effect(KingdomVariable.PoliticalSupport, 15), Effect(KingdomVariable.Wealth, -10), Effect(KingdomVariable.PopularSupport, -5)),
                    Choice("EVT_003_B", "Recusar com elegância: o luto pelo velho príncipe ainda pesa.",
                        "Alguns admiram sua sobriedade. Outros anotam a recusa em livros que não esquecem.",
                        Effect(KingdomVariable.Reputation, 5), Effect(KingdomVariable.PoliticalSupport, -10)),
                    Choice("EVT_003_C", "Um banquete modesto, com as portas abertas ao povo.",
                        "A praça come à mesa do príncipe. Os nobres sorriem com os dentes, não com os olhos.",
                        Effect(KingdomVariable.PopularSupport, 10), Effect(KingdomVariable.PoliticalSupport, -5), Effect(KingdomVariable.Wealth, -5)),
                    Choice("EVT_003_D", "Aceitar — mas exigir que as casas paguem os custos.",
                        "Os nobres pagam e brindam à sua saúde com taças apertadas. Audácia também é uma forma de coroa.",
                        Effect(KingdomVariable.Wealth, 5), Effect(KingdomVariable.PoliticalSupport, -5), Effect(KingdomVariable.Reputation, 5))
                });

            EventDefinitionSO evt004 = Event("EVT_004_GraoDesaparecido", "EVT_004_GRAO_DESAPARECIDO",
                "O Grão Desaparecido", marta,
                new[]
                {
                    Line("Marta", "Alteza, me chamo Marta. Falo pelos mercados, pelos fornos e pelas filas que crescem."),
                    Line("Marta", "Os estoques de grão do celeiro público sumiram antes da feira. Alguém lucra com a fome que vem."),
                    Line("Marta", "O povo ainda não culpa o trono. Ainda.")
                },
                "O que fazer sobre o grão desaparecido?",
                new[]
                {
                    Choice("EVT_004_A", "Abrir investigação pública e punir os culpados diante da praça.",
                        "A investigação revela mãos nobres no desvio. A verdade alimenta a praça — e indigesta os salões.",
                        Effect(KingdomVariable.Reputation, 10), Effect(KingdomVariable.PopularSupport, 5), Effect(KingdomVariable.PoliticalSupport, -5), Effect(KingdomVariable.Stability, -5)),
                    Choice("EVT_004_B", "Comprar grão de emergência do vale vizinho.",
                        "O pão volta às mesas antes que a fome vire memória. O preço fica registrado nos cofres.",
                        Effect(KingdomVariable.Wealth, -15), Effect(KingdomVariable.PopularSupport, 10), Effect(KingdomVariable.Stability, 5)),
                    Choice("EVT_004_C", "Racionar o que resta sob guarda militar.",
                        "As filas andam em silêncio sob o olhar das lanças. Há ordem nas ruas — e fome nos olhos.",
                        Effect(KingdomVariable.Fear, 10), Effect(KingdomVariable.PopularSupport, -10), Effect(KingdomVariable.Stability, 5)),
                    Choice("EVT_004_D", "Declarar que o boato é exagero e nada fazer.",
                        "Por uma semana, nada acontece. Depois, o preço do pão fala mais alto que os arautos.",
                        Effect(KingdomVariable.Wealth, 5), Effect(KingdomVariable.PopularSupport, -10), Effect(KingdomVariable.Stability, -5), Effect(KingdomVariable.Reputation, -5))
                });

            // ----------------------------------------------------------------
            // Dia 2 — A Corda Esticada
            // ----------------------------------------------------------------

            EventDefinitionSO evt005 = Event("EVT_005_CartaDoDucado", "EVT_005_CARTA_DUCADO",
                "A Carta do Ducado", caterina,
                new[]
                {
                    Line("Caterina", "Alteza. Caterina di Ferrante, embaixadora do Ducado de Morvano."),
                    Line("Caterina", "Meu senhor oferece aliança: mil lanças e o ouro que as acompanha, à disposição do seu trono."),
                    Line("Caterina", "Em troca, pede apenas o porto de Sal Maggiore e... gratidão. A gratidão é a parte mais cara, claro.")
                },
                "Como responder à oferta do Ducado?",
                new[]
                {
                    Choice("EVT_005_A", "Aceitar a aliança e ceder o porto.",
                        "As lanças do Ducado marcham sob sua bandeira. No cais de Sal Maggiore, arriaram a que era sua.",
                        Effect(KingdomVariable.MilitaryStrength, 15), Effect(KingdomVariable.Wealth, 5), Effect(KingdomVariable.Reputation, -10), Effect(KingdomVariable.Stability, -5)),
                    Choice("EVT_005_B", "Recusar com cortesia firme: o principado não se vende.",
                        "Caterina sorri como quem guarda a resposta para outro dia. O reino ergue a cabeça — e fica sozinho com ela.",
                        Effect(KingdomVariable.Reputation, 10), Effect(KingdomVariable.MilitaryStrength, -5), Effect(KingdomVariable.PoliticalSupport, 5)),
                    Choice("EVT_005_C", "Negociar: aliança sim, porto não — oferecer rotas comerciais.",
                        "O acordo nasce menor e mais honesto. Ninguém celebra, ninguém afia facas.",
                        Effect(KingdomVariable.Stability, 5), Effect(KingdomVariable.Wealth, -5), Effect(KingdomVariable.Reputation, 5), Effect(KingdomVariable.MilitaryStrength, 5)),
                    Choice("EVT_005_D", "Fingir interesse e ganhar tempo para sondar o Ducado.",
                        "A diplomacia vira jogo de espelhos. Isabetta ganha trabalho; o Ducado, suspeitas.",
                        Effect(KingdomVariable.Stability, 5), Effect(KingdomVariable.Reputation, -5))
                });

            EventDefinitionSO evt006 = Event("EVT_006_RumorConspiracao", "EVT_006_RUMOR_CONSPIRACAO",
                "Rumor de Conspiração", isabetta,
                new[]
                {
                    Line("Isabetta", "Alteza, meus ouvidos na corte trouxeram algo que não pode esperar."),
                    Line("Isabetta", "Dois senhores das casas menores falaram em 'sucessão prematura' atrás de portas fechadas. Há nomes, há datas, há ouro trocando de mãos."),
                    Line("Isabetta", "Posso agir de várias maneiras. Todas têm preço.")
                },
                "Como agir contra a conspiração?",
                new[]
                {
                    Choice("EVT_006_A", "Prendê-los esta noite, sem julgamento.",
                        "As correntes falam mais alto que as provas. A corte aprende a sussurrar ainda mais baixo.",
                        Effect(KingdomVariable.Fear, 15), Effect(KingdomVariable.PoliticalSupport, -10), Effect(KingdomVariable.Stability, 5), Effect(KingdomVariable.Loyalty, 5)),
                    Choice("EVT_006_B", "Vigiar em silêncio e deixá-los enforcar-se com a própria corda.",
                        "Isabetta tece a teia com paciência. Os conspiradores dormem tranquilos — por enquanto, e por engano.",
                        Effect(KingdomVariable.Loyalty, 5), Effect(KingdomVariable.Stability, 5), Effect(KingdomVariable.Fear, 5)),
                    Choice("EVT_006_C", "Confrontá-los publicamente e exigir juramento de lealdade.",
                        "Os dois juram de joelhos diante da corte. Juramentos arrancados valem o mármore em que ecoam.",
                        Effect(KingdomVariable.Reputation, 5), Effect(KingdomVariable.PoliticalSupport, -10), Effect(KingdomVariable.Fear, 5), Effect(KingdomVariable.Loyalty, -5)),
                    Choice("EVT_006_D", "Ignorar: rumores são o esporte favorito da corte.",
                        "Talvez fosse só conversa. O problema de ignorar sementes é descobrir tarde demais o que floresceu.",
                        Effect(KingdomVariable.Stability, -10), Effect(KingdomVariable.Loyalty, -10))
                });

            EventDefinitionSO evt007 = Event("EVT_007_JulgamentoDoCapitao", "EVT_007_JULGAMENTO_CAPITAO",
                "O Julgamento do Capitão", vittore,
                new[]
                {
                    Line("Vittore", "Alteza, trago um caso que envergonha minha farda."),
                    Line("Vittore", "O capitão Druso, herói da fronteira, saqueou uma aldeia sob sua proteção. Levou grão, gado e a dignidade de quem jurou defender."),
                    Line("Vittore", "Os homens o amam. A aldeia exige a corda. A decisão, pela lei, é sua.")
                },
                "Qual é a sentença do capitão Druso?",
                new[]
                {
                    Choice("EVT_007_A", "A forca, diante da aldeia saqueada.",
                        "A aldeia assiste em silêncio à justiça. Nos quartéis, brindam ao capitão morto e estudam o príncipe vivo.",
                        Effect(KingdomVariable.PopularSupport, 10), Effect(KingdomVariable.Fear, 10), Effect(KingdomVariable.MilitaryStrength, -10), Effect(KingdomVariable.Loyalty, -5)),
                    Choice("EVT_007_B", "Degradá-lo e fazê-lo reconstruir a aldeia com as próprias mãos.",
                        "Druso carrega pedras onde antes carregou tochas. Há quem chame isso de sabedoria; ele chama de sentença mais longa.",
                        Effect(KingdomVariable.Reputation, 10), Effect(KingdomVariable.PopularSupport, 5), Effect(KingdomVariable.MilitaryStrength, -5)),
                    Choice("EVT_007_C", "Absolvê-lo: a fronteira precisa de heróis, não de cadáveres.",
                        "O exército ruge o seu nome. Na aldeia, enterram a confiança no trono junto com o que restou da colheita.",
                        Effect(KingdomVariable.MilitaryStrength, 10), Effect(KingdomVariable.Loyalty, 10), Effect(KingdomVariable.PopularSupport, -15), Effect(KingdomVariable.Reputation, -10)),
                    Choice("EVT_007_D", "Julgamento secreto: exílio silencioso e indenização à aldeia.",
                        "O ouro cobre os telhados queimados e o silêncio cobre o resto. Ninguém fica satisfeito — e ninguém se revolta.",
                        Effect(KingdomVariable.Wealth, -10), Effect(KingdomVariable.Stability, 5), Effect(KingdomVariable.Reputation, -5), Effect(KingdomVariable.MilitaryStrength, 5))
                });

            EventDefinitionSO evt008 = Event("EVT_008_DizimoDoTemplo", "EVT_008_DIZIMO_TEMPLO",
                "O Dízimo do Templo", ruggiero,
                new[]
                {
                    Line("Ruggiero", "Alteza, volto como mensageiro de um assunto... delicado. O Alto Prior do Templo da Chama pede audiência através de mim."),
                    Line("Ruggiero", "O Templo deseja isenção perpétua de impostos sobre suas terras. Em troca, oferece rezar pela alma do principado."),
                    Line("Ruggiero", "As terras do Templo são um quinto do vale, devo lembrar. Almas não pagam estradas.")
                },
                "Que resposta dar ao Templo da Chama?",
                new[]
                {
                    Choice("EVT_008_A", "Conceder a isenção e pedir a bênção pública do Prior.",
                        "Os sinos dobram em seu nome no dia seguinte. A fé do povo cresce; a do tesoureiro, definha.",
                        Effect(KingdomVariable.PoliticalSupport, 5), Effect(KingdomVariable.PopularSupport, 10), Effect(KingdomVariable.Wealth, -10)),
                    Choice("EVT_008_B", "Negar: diante da lei, o Templo é terra como qualquer outra.",
                        "O Prior recebe a recusa com um sorriso de quem reza — e arquiva. Nas missas, a palavra 'ímpio' aparece com frequência nova.",
                        Effect(KingdomVariable.Wealth, 10), Effect(KingdomVariable.PopularSupport, -10), Effect(KingdomVariable.Stability, -5), Effect(KingdomVariable.Reputation, 5)),
                    Choice("EVT_008_C", "Isenção parcial, em troca de o Templo sustentar os pobres do vale.",
                        "Os celeiros do Templo se abrem aos famintos com o seu selo na porta. Caridade com remetente também é governo.",
                        Effect(KingdomVariable.PopularSupport, 10), Effect(KingdomVariable.Wealth, -5), Effect(KingdomVariable.Reputation, 5)),
                    Choice("EVT_008_D", "Adiar a resposta e auditar discretamente as riquezas do Templo.",
                        "Os contadores entram pelos fundos enquanto os fiéis saem pela frente. O que encontram renderia muitos sermões.",
                        Effect(KingdomVariable.Fear, 5), Effect(KingdomVariable.Stability, 5), Effect(KingdomVariable.Reputation, -5))
                });

            // ----------------------------------------------------------------
            // Dia 3 — O Preço da Coroa
            // ----------------------------------------------------------------

            EventDefinitionSO evt009 = Event("EVT_009_UltimatoDoDucado", "EVT_009_ULTIMATO_DUCADO",
                "O Ultimato do Ducado", caterina,
                new[]
                {
                    Line("Caterina", "Alteza. Sem reverências hoje: meu senhor mandou contar as lanças na fronteira para que eu não precisasse exagerar."),
                    Line("Caterina", "Cinco mil homens acampam a dois dias de marcha. O Ducado exige tratado de vassalagem — ou promete 'visitar' o vale."),
                    Line("Caterina", "Pessoalmente, lamento. Profissionalmente, aguardo sua resposta até o anoitecer.")
                },
                "Como responder ao ultimato de Morvano?",
                new[]
                {
                    Choice("EVT_009_A", "Mobilizar o exército e guarnecer a fronteira.",
                        "O vale inteiro escuta os tambores. As lanças do principado formam diante das do Ducado — e o inverno decidirá quem pisca.",
                        Effect(KingdomVariable.Wealth, -15), Effect(KingdomVariable.Fear, 10), Effect(KingdomVariable.MilitaryStrength, 5), Effect(KingdomVariable.Loyalty, 5), Effect(KingdomVariable.Stability, -5)),
                    Choice("EVT_009_B", "Aceitar a vassalagem para poupar o povo da guerra.",
                        "Nenhuma aldeia arde. Nos mapas do Ducado, seu principado agora aparece em letra menor.",
                        Effect(KingdomVariable.Stability, 10), Effect(KingdomVariable.Reputation, -15), Effect(KingdomVariable.PoliticalSupport, -10), Effect(KingdomVariable.PopularSupport, 5)),
                    Choice("EVT_009_C", "Propor casamento dinástico entre as casas.",
                        "Caterina ergue a sobrancelha — e leva a proposta. Guerras já foram impedidas por menos; tronos já foram perdidos por isso.",
                        Effect(KingdomVariable.PoliticalSupport, 10), Effect(KingdomVariable.Reputation, 5), Effect(KingdomVariable.Stability, 5), Effect(KingdomVariable.PopularSupport, -5)),
                    Choice("EVT_009_D", "Subornar os generais do Ducado para 'atrasarem' a marcha.",
                        "O ouro atravessa a fronteira de noite. A marcha 'encontra dificuldades logísticas'. Ninguém pergunta; todos sabem.",
                        Effect(KingdomVariable.Wealth, -15), Effect(KingdomVariable.Fear, 5), Effect(KingdomVariable.Stability, 5), Effect(KingdomVariable.Reputation, -5))
                });

            EventDefinitionSO evt010 = Event("EVT_010_MarchaDaFome", "EVT_010_MARCHA_DA_FOME",
                "A Marcha da Fome", marta,
                new[]
                {
                    Line("Marta", "Alteza, não venho sozinha desta vez. Atrás de mim, na estrada, caminham mil estômagos vazios."),
                    Line("Marta", "O inverno comeu o que a crise deixou. As aldeias do sul marcham para o castelo — não com armas, com panelas."),
                    Line("Marta", "Amanhã estarão nos portões. O que encontrarão quando chegarem?")
                },
                "O que a marcha encontrará nos portões?",
                new[]
                {
                    Choice("EVT_010_A", "Os celeiros reais abertos e sopa nos pátios.",
                        "O castelo cheira a pão pela primeira vez em anos. O tesoureiro chora; a praça canta.",
                        Effect(KingdomVariable.PopularSupport, 15), Effect(KingdomVariable.Wealth, -15), Effect(KingdomVariable.Stability, 5)),
                    Choice("EVT_010_B", "Terras confiscadas dos conspiradores, distribuídas aos famintos.",
                        "Lavradores entram em campos que eram de senhores. O povo planta; a nobreza conspira com mais método.",
                        Effect(KingdomVariable.PopularSupport, 10), Effect(KingdomVariable.PoliticalSupport, -15), Effect(KingdomVariable.Loyalty, -5), Effect(KingdomVariable.Stability, 5)),
                    Choice("EVT_010_C", "Portões fechados e arqueiros nas muralhas.",
                        "A marcha para diante das setas e acampa no frio. Toda noite, as fogueiras deles lembram ao castelo que continuam lá.",
                        Effect(KingdomVariable.Fear, 15), Effect(KingdomVariable.PopularSupport, -15), Effect(KingdomVariable.Stability, -10)),
                    Choice("EVT_010_D", "Trabalho nas obras da muralha em troca de comida.",
                        "A fome vira pedra sobre pedra. Não é caridade nem chicote — é um contrato, e contratos o povo entende.",
                        Effect(KingdomVariable.Wealth, -5), Effect(KingdomVariable.PopularSupport, 5), Effect(KingdomVariable.MilitaryStrength, 5), Effect(KingdomVariable.Stability, 5))
                });

            EventDefinitionSO evt011 = Event("EVT_011_PrecoDaLealdade", "EVT_011_PRECO_DA_LEALDADE",
                "O Preço da Lealdade", cesare,
                new[]
                {
                    Line("Cesare", "Alteza, sou Cesare. Servi ao velho príncipe como conselheiro — e guardei os segredos dele até a sepultura."),
                    Line("Cesare", "Guardo também um segredo seu. A carta que sua mão escreveu antes da sucessão... aquela que certas casas pagariam caro para ler."),
                    Line("Cesare", "Não é uma ameaça. É uma oferta de emprego: faça-me chanceler, e minha memória continuará excelente — e exclusivamente sua.")
                },
                "O que fazer com Cesare e seu segredo?",
                new[]
                {
                    Choice("EVT_011_A", "Nomeá-lo chanceler, como pede.",
                        "Cesare assume o selo com um sorriso discreto. É competente, afinal. O preço só aparecerá na próxima negociação.",
                        Effect(KingdomVariable.PoliticalSupport, 10), Effect(KingdomVariable.Loyalty, 5), Effect(KingdomVariable.Reputation, -5), Effect(KingdomVariable.Stability, 5)),
                    Choice("EVT_011_B", "Recusar e expor a chantagem à corte antes que ele aja.",
                        "A corte ouve a carta da sua própria boca, sem o veneno do mistério. Dói — e desarma. Cesare deixa a cidade ao amanhecer.",
                        Effect(KingdomVariable.Reputation, 10), Effect(KingdomVariable.PoliticalSupport, -10), Effect(KingdomVariable.Loyalty, -5), Effect(KingdomVariable.Stability, -5)),
                    Choice("EVT_011_C", "Fazê-lo desaparecer discretamente.",
                        "Cesare não comparece ao conselho. Nem ao seguinte. Na corte, ninguém pergunta — e é exatamente isso que assusta.",
                        Effect(KingdomVariable.Fear, 10), Effect(KingdomVariable.Loyalty, 5), Effect(KingdomVariable.Stability, -5), Effect(KingdomVariable.Reputation, -5)),
                    Choice("EVT_011_D", "Comprar o silêncio com ouro, sem cargo.",
                        "Cesare aceita a bolsa com a elegância de quem já cobrou de príncipes melhores. Silêncio alugado vence todo mês.",
                        Effect(KingdomVariable.Wealth, -10), Effect(KingdomVariable.Stability, 5), Effect(KingdomVariable.Loyalty, -5))
                });

            EventDefinitionSO evt012 = Event("EVT_012_HoraDoDecreto", "EVT_012_HORA_DO_DECRETO",
                "A Hora do Decreto", isabetta,
                new[]
                {
                    Line("Isabetta", "Alteza, três dias. O reino já sabe quem o senhor não é. Hoje, com um decreto, dirá quem é."),
                    Line("Isabetta", "A corte, a praça, os quartéis e os vizinhos — todos lerão o mesmo pergaminho, e cada um procurará nele o próprio nome."),
                    Line("Isabetta", "O escrivão aguarda. Que governo escrevemos?")
                },
                "Qual será o Decreto da Coroa?",
                new[]
                {
                    Choice("EVT_012_A", "Decreto do Povo: pão garantido e voz às aldeias no conselho.",
                        "O pergaminho é lido nas praças antes das cortes. Há festa nas aldeias e gelo nos salões.",
                        Effect(KingdomVariable.PopularSupport, 15), Effect(KingdomVariable.PoliticalSupport, -10), Effect(KingdomVariable.Wealth, -5)),
                    Choice("EVT_012_B", "Decreto da Ordem: tribunais marciais e toque de recolher.",
                        "O vale inteiro passa a dormir cedo. As ruas ficam seguras, vazias e atentas.",
                        Effect(KingdomVariable.Fear, 15), Effect(KingdomVariable.Stability, 10), Effect(KingdomVariable.PopularSupport, -10)),
                    Choice("EVT_012_C", "Decreto da Glória: festivais, monumentos e arautos em todas as vilas.",
                        "Seu nome viaja mais rápido que os impostos que o financiam. Brilho também é argamassa — até a primeira chuva.",
                        Effect(KingdomVariable.Reputation, 15), Effect(KingdomVariable.Wealth, -10), Effect(KingdomVariable.Stability, -5)),
                    Choice("EVT_012_D", "Decreto do Equilíbrio: um conselho com nobres, povo e exército.",
                        "Ninguém ganha tudo e ninguém fica de fora. É o tipo de decreto que não inspira canções — apenas anos de governo.",
                        Effect(KingdomVariable.Stability, 10), Effect(KingdomVariable.PoliticalSupport, 5), Effect(KingdomVariable.PopularSupport, 5), Effect(KingdomVariable.Loyalty, 5), Effect(KingdomVariable.Reputation, -5))
                });

            // ----------------------------------------------------------------
            // Variantes condicionais
            // ----------------------------------------------------------------

            EventDefinitionSO evtV01 = Event("EVT_V01_SussurrosDeMedo", "EVT_V01_SUSSURROS_DE_MEDO",
                "Sussurros de Medo", isabetta,
                new[]
                {
                    Line("Isabetta", "Alteza, preciso relatar algo incomum: o silêncio."),
                    Line("Isabetta", "Meus informantes não trazem mais rumores — as pessoas têm medo até de sussurrar. Mercadores desviam do castelo. Famílias atravessam a fronteira de noite."),
                    Line("Isabetta", "O medo obedece rápido, mas governa mal um reino vazio.")
                },
                "Como responder ao silêncio do medo?",
                new[]
                {
                    Choice("EVT_V01_A", "Anistia pública e portões abertos por uma semana.",
                        "Aos poucos, as vozes voltam às praças — desafinadas, mas vivas.",
                        Effect(KingdomVariable.Fear, -15), Effect(KingdomVariable.PopularSupport, 10), Effect(KingdomVariable.Stability, -5)),
                    Choice("EVT_V01_B", "Manter o punho: medo é obediência garantida.",
                        "O vale obedece como um cemitério bem administrado.",
                        Effect(KingdomVariable.Fear, 10), Effect(KingdomVariable.PopularSupport, -10), Effect(KingdomVariable.Stability, 5)),
                    Choice("EVT_V01_C", "Espetáculo de clemência: perdoar um condenado famoso diante da praça.",
                        "A praça chora com o perdoado. O medo recua um passo — e fica observando o teatro.",
                        Effect(KingdomVariable.Fear, -5), Effect(KingdomVariable.Reputation, 10), Effect(KingdomVariable.PopularSupport, 5))
                },
                Cond(KingdomVariable.Fear, 60, 100));

            EventDefinitionSO evtV02 = Event("EVT_V02_CofresVazios", "EVT_V02_COFRES_VAZIOS",
                "Cofres Vazios", ruggiero,
                new[]
                {
                    Line("Ruggiero", "Alteza, os credores das grandes casas me procuraram. Falam alto demais para o meu gosto."),
                    Line("Ruggiero", "O tesouro está raso a ponto de se ver o fundo. As casas sabem — e abutres contam moedas melhor que ninguém."),
                    Line("Ruggiero", "Há ofertas na mesa. Nenhuma é generosa; todas são possíveis.")
                },
                "Como encher os cofres vazios?",
                new[]
                {
                    Choice("EVT_V02_A", "Empréstimo das grandes casas, com juros e sorrisos.",
                        "O ouro entra em carroças brasonadas. Agora o trono deve às casas — e dívida é coleira comprida.",
                        Effect(KingdomVariable.Wealth, 15), Effect(KingdomVariable.PoliticalSupport, 5), Effect(KingdomVariable.Loyalty, -5), Effect(KingdomVariable.Stability, -5)),
                    Choice("EVT_V02_B", "Vender títulos de nobreza a mercadores ricos.",
                        "Três mercadores acordam barões. O sangue azul da corte ferve diante da tinta fresca.",
                        Effect(KingdomVariable.Wealth, 15), Effect(KingdomVariable.PoliticalSupport, -10), Effect(KingdomVariable.Reputation, -5)),
                    Choice("EVT_V02_C", "Imposto extraordinário de guerra — sem guerra.",
                        "O coletor passa duas vezes no mesmo mês. As portas se fecham mais rápido a cada visita.",
                        Effect(KingdomVariable.Wealth, 10), Effect(KingdomVariable.PopularSupport, -10), Effect(KingdomVariable.Fear, 5), Effect(KingdomVariable.Reputation, -5)),
                    Choice("EVT_V02_D", "Cortar a própria corte: metade dos criados, banquetes e veludos.",
                        "Um príncipe que janta sopa dá um exemplo incômodo. A praça respeita; a corte morde o guardanapo.",
                        Effect(KingdomVariable.Wealth, 5), Effect(KingdomVariable.Reputation, 10), Effect(KingdomVariable.PoliticalSupport, -5))
                },
                Cond(KingdomVariable.Wealth, 0, 25));

            EventDefinitionSO evtV03 = Event("EVT_V03_GeneraisInquietos", "EVT_V03_GENERAIS_INQUIETOS",
                "Generais Inquietos", vittore,
                new[]
                {
                    Line("Vittore", "Alteza, venho fardado por respeito ao cargo — não chame a guarda, ou alguém fará uma bobagem."),
                    Line("Vittore", "Os oficiais se reuniram ontem sem me convidar. Quando generais jantam sozinhos, príncipes deviam perder o sono."),
                    Line("Vittore", "Ainda posso segurá-los. Diga-me com o quê.")
                },
                "Como segurar os oficiais?",
                new[]
                {
                    Choice("EVT_V03_A", "Dobrar o soldo dos oficiais e prometer terras.",
                        "Lealdade comprada é lealdade ainda assim. Os jantares secretos viram brindes ao trono.",
                        Effect(KingdomVariable.Wealth, -15), Effect(KingdomVariable.Loyalty, 15), Effect(KingdomVariable.MilitaryStrength, 5)),
                    Choice("EVT_V03_B", "Prender os cabeças antes que ajam.",
                        "Três coronéis amanhecem nas masmorras. O exército engole seco e bate continência mais firme — por ora.",
                        Effect(KingdomVariable.Fear, 10), Effect(KingdomVariable.MilitaryStrength, -10), Effect(KingdomVariable.Loyalty, 5), Effect(KingdomVariable.Stability, -5)),
                    Choice("EVT_V03_C", "Assumir o comando pessoalmente e dormir nos quartéis uma semana.",
                        "Um príncipe que come o rancho dos soldados compra algo que ouro não paga. Vittore, pela primeira vez, sorri.",
                        Effect(KingdomVariable.Loyalty, 10), Effect(KingdomVariable.Reputation, 5), Effect(KingdomVariable.MilitaryStrength, 5)),
                    Choice("EVT_V03_D", "Dissolver o conselho de oficiais e promover sargentos fiéis.",
                        "Cabeças novas sobem com gratidão fresca. As antigas guardam o rancor em baús de campanha.",
                        Effect(KingdomVariable.Loyalty, 5), Effect(KingdomVariable.MilitaryStrength, -5), Effect(KingdomVariable.Fear, 5), Effect(KingdomVariable.PoliticalSupport, -5))
                },
                Cond(KingdomVariable.Loyalty, 0, 30));

            EventDefinitionSO evtV04 = Event("EVT_V04_FavoritoDoPovo", "EVT_V04_FAVORITO_DO_POVO",
                "O Favorito do Povo", ruggiero,
                new[]
                {
                    Line("Ruggiero", "Alteza, a corte me enviou com um aviso amigável. O senhor sabe como são os avisos amigáveis."),
                    Line("Ruggiero", "A praça canta seu nome, os mercados penduram seu retrato. As grandes casas acham tudo... encantador. E aterrorizante."),
                    Line("Ruggiero", "Um príncipe amado pelo povo não precisa de nobres. Os nobres sabem fazer essa conta.")
                },
                "O que fazer com o amor do povo e o medo dos nobres?",
                new[]
                {
                    Choice("EVT_V04_A", "Tranquilizar as casas com cargos e privilégios renovados.",
                        "Os salões respiram aliviados. A praça nota os novos brasões nas carruagens — e canta um pouco mais baixo.",
                        Effect(KingdomVariable.PoliticalSupport, 10), Effect(KingdomVariable.PopularSupport, -5), Effect(KingdomVariable.Wealth, -5)),
                    Choice("EVT_V04_B", "Usar o povo como aviso: o trono não depende mais dos salões.",
                        "A mensagem chega límpida às grandes casas. Ovação na praça, silêncio nos salões — e cartas viajando de noite.",
                        Effect(KingdomVariable.PopularSupport, 5), Effect(KingdomVariable.PoliticalSupport, -15), Effect(KingdomVariable.Fear, 5)),
                    Choice("EVT_V04_C", "Unir os dois: festa do principado com povo e nobreza juntos.",
                        "Por uma noite, o vale inteiro dança no mesmo pátio. Custa caro fazer mundos diferentes dividirem o mesmo vinho.",
                        Effect(KingdomVariable.Stability, 5), Effect(KingdomVariable.PopularSupport, 5), Effect(KingdomVariable.PoliticalSupport, 5), Effect(KingdomVariable.Wealth, -10))
                },
                Cond(KingdomVariable.PopularSupport, 70, 100));

            // ----------------------------------------------------------------
            // Dias
            // ----------------------------------------------------------------

            DayDefinitionSO day1 = Day("DAY_1_OPrimeiroTeste", 1, "O Primeiro Teste",
                "O trono mudou de dono. O reino observa.",
                Slot(evt001), Slot(evt002), Slot(evt003), Slot(evt004));

            DayDefinitionSO day2 = Day("DAY_2_ACordaEsticada", 2, "A Corda Esticada",
                "Os primeiros decretos ecoam. Agora vêm as respostas.",
                Slot(evt005), Slot(evt006, evtV01), Slot(evt007), Slot(evt008, evtV02));

            DayDefinitionSO day3 = Day("DAY_3_OPrecoDaCoroa", 3, "O Preço da Coroa",
                "Três dias de coroa. As contas chegam todas no mesmo dia.",
                Slot(evt009), Slot(evt010, evtV04), Slot(evt011, evtV03), Slot(evt012));

            // ----------------------------------------------------------------
            // Finais
            // ----------------------------------------------------------------

            EndingDefinitionSO endColapso = Ending("END_COLAPSO", "Colapso do Estado",
                "As instituições do principado ruíram como um arco sem pedra central. Sem estabilidade, nenhuma coroa encontra cabeça onde repousar: conselhos se dissolvem, guarnições debandam, e o vale se fragmenta em feudos famintos.\n\nSeu nome entra para as crônicas como um aviso — não como um capítulo.",
                EndingType.ImmediateDefeat, 0, false,
                Cond(KingdomVariable.Stability, 0, 0));

            EndingDefinitionSO endGolpe = Ending("END_GOLPE", "Golpe no Escuro",
                "Vieram de madrugada, com selos quebrados e espadas limpas. Nenhum guarda gritou — ninguém achou que valesse a pena. A corte que o senhor perdeu e o exército que deixou de pagar assinaram juntos o mesmo documento: a sua abdicação.\n\nHá um navio esperando. É mais cortesia do que costumam oferecer.",
                EndingType.CheckpointDefeat, 10, false,
                Cond(KingdomVariable.Loyalty, 0, 10), Cond(KingdomVariable.PoliticalSupport, 0, 20));

            EndingDefinitionSO endRevolta = Ending("END_REVOLTA", "A Praça em Chamas",
                "Começou nos mercados, com panelas vazias batendo umas nas outras. Sem amor e sem medo, nada segurava a praça — e a praça veio. Os portões do castelo não foram derrubados: foram abertos por dentro, por criados que também tinham fome.\n\nA história chamará isso de levante. O povo chama de cobrança.",
                EndingType.CheckpointDefeat, 11, false,
                Cond(KingdomVariable.PopularSupport, 0, 10), Cond(KingdomVariable.Fear, 0, 49));

            EndingDefinitionSO endTirania = Ending("END_TIRANIA", "Tirano Sem Trono",
                "O medo funcionou até o dia em que ficou maior que a recompensa de obedecer. Carrascos desertam, espiões vendem segredos em dobro, e o silêncio que o senhor cultivou esconde agora todas as lâminas.\n\nTiranos não caem por barulho — caem porque, no fim, ninguém mais avisa quando a queda começa.",
                EndingType.CheckpointDefeat, 12, false,
                Cond(KingdomVariable.Fear, 90, 100), Cond(KingdomVariable.PopularSupport, 0, 15), Cond(KingdomVariable.Loyalty, 0, 20));

            EndingDefinitionSO endFalencia = Ending("END_FALENCIA", "Coroa de Dívidas",
                "A coroa empenhada, os soldos suspensos, os credores na antecâmara. O principado não foi conquistado — foi executado, item por item, como um inventário. O Ducado comprou as dívidas e, com elas, o vale.\n\nDizem que o último decreto que o senhor assinou foi a própria fatura.",
                EndingType.CheckpointDefeat, 13, false,
                Cond(KingdomVariable.Wealth, 0, 5), Cond(KingdomVariable.Stability, 0, 25));

            EndingDefinitionSO endMaquiavel = Ending("END_MAQUIAVEL", "O Príncipe de Maquiavel",
                "Temido na medida, amado o bastante, respeitado além das fronteiras. O senhor compreendeu o que o florentino escreveu: a virtù não é bondade nem crueldade, mas o domínio exato de ambas no momento exato.\n\nO principado prospera, os inimigos hesitam, e as crônicas registram um governante que nenhum vizinho ousa testar. O Príncipe, afinal, não era um livro — era um espelho.",
                EndingType.Special, 20, false,
                Cond(KingdomVariable.Stability, 70, 100), Cond(KingdomVariable.Reputation, 60, 100),
                Cond(KingdomVariable.Fear, 40, 70), Cond(KingdomVariable.PopularSupport, 40, 100));

            EndingDefinitionSO endConciliador = Ending("END_CONCILIADOR", "O Bem-Amado",
                "O senhor escolheu ser amado — e, contra o conselho dos cínicos, sobreviveu a isso. As praças trabalham com vontade, as estradas se enchem de comércio, e o trono se apoia em algo raro: gratidão genuína.\n\nQue os nobres murmurem e os vizinhos esperem; enquanto o povo puser a mesa, há principado. Um governo de favor é um jardim: lindo, vivo — e exigindo rega eterna.",
                EndingType.Final, 30, false,
                Cond(KingdomVariable.PopularSupport, 65, 100), Cond(KingdomVariable.Fear, 0, 40));

            EndingDefinitionSO endAutoritario = Ending("END_AUTORITARIO", "A Paz do Medo",
                "A paz reina no vale — a paz dos toques de recolher, dos tribunais rápidos e das janelas fechadas. Ninguém conspira, ninguém protesta, ninguém se atreve.\n\nO senhor governa um relógio perfeito e gelado, e sabe melhor do que ninguém o preço da corda esticada: ela nunca pode afrouxar. Nem uma noite. Nem uma vez.",
                EndingType.Final, 31, false,
                Cond(KingdomVariable.Fear, 65, 100));

            EndingDefinitionSO endPragmatico = Ending("END_PRAGMATICO", "O Equilibrista",
                "Nenhuma canção será composta sobre seu governo — e isso, o senhor aprendeu, é o maior dos elogios. As contas fecham, as facções se equilibram, as crises morrem pequenas.\n\nO principado atravessa os anos como um navio bem lastreado: sem glória, sem naufrágio. O cálculo frio não aquece ninguém, mas mantém todos vivos.",
                EndingType.Final, 32, false,
                Cond(KingdomVariable.Stability, 55, 100));

            EndingDefinitionSO endInstavel = Ending("END_INSTAVEL", "Um Trono de Vidro",
                "O trono continua seu — por enquanto. Mas o principado fecha o terceiro dia como uma mesa de três pernas: de pé, desde que ninguém se apoie.\n\nNobres ressentidos, povo desconfiado, cofres incertos, vizinhos atentos. O senhor governa, sim. A pergunta que o vale inteiro faz em voz baixa é: até quando?",
                EndingType.Final, 99, true);

            // ----------------------------------------------------------------
            // Campanha
            // ----------------------------------------------------------------

            CampaignDefinitionSO campaign = BuilderUtils.CreateOrLoadAsset<CampaignDefinitionSO>(CampaignPath);
            campaign.days = new[] { day1, day2, day3 };
            campaign.endings = new[]
            {
                endColapso, endGolpe, endRevolta, endTirania, endFalencia,
                endMaquiavel, endConciliador, endAutoritario, endPragmatico, endInstavel
            };
            EditorUtility.SetDirty(campaign);

            AssetDatabase.SaveAssets();
            Debug.Log("[CampaignDatabaseBuilder] Banco de dados atualizado: 6 personagens, 16 eventos, 3 dias, 10 finais.");
            return campaign;
        }

        // --------------------------------------------------------------------
        // Helpers de autoria
        // --------------------------------------------------------------------

        private static CharacterDefinitionSO Character(string id, string displayName, string role, Color color, CharacterGender gender)
        {
            var asset = BuilderUtils.CreateOrLoadAsset<CharacterDefinitionSO>(CharactersRoot + id + ".asset");
            asset.characterId = id;
            asset.displayName = displayName;
            asset.role = role;
            asset.gender = gender;
            asset.capsuleColor = color;
            asset.portrait = PortraitGenerator.EnsurePortrait(asset);
            EditorUtility.SetDirty(asset);
            CharactersByName[displayName] = asset;
            return asset;
        }

        private static EventDefinitionSO Event(string fileName, string eventId, string title,
            CharacterDefinitionSO speaker, DialogueLine[] introLines, string questionText,
            DecisionChoice[] choices, params EventCondition[] conditions)
        {
            var asset = BuilderUtils.CreateOrLoadAsset<EventDefinitionSO>(EventsRoot + fileName + ".asset");
            asset.eventId = eventId;
            asset.title = title;
            asset.speaker = speaker;
            asset.introLines = introLines;
            asset.questionText = questionText;
            asset.choices = choices;
            asset.conditions = conditions != null && conditions.Length > 0 ? conditions : new EventCondition[0];
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static DayDefinitionSO Day(string fileName, int number, string title, string introNotification, params AudienceSlot[] slots)
        {
            var asset = BuilderUtils.CreateOrLoadAsset<DayDefinitionSO>(DaysRoot + fileName + ".asset");
            asset.dayNumber = number;
            asset.dayTitle = title;
            asset.introNotification = introNotification;
            asset.audiences = slots;
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static EndingDefinitionSO Ending(string id, string title, string narrative,
            EndingType type, int priority, bool isFallback, params EventCondition[] conditions)
        {
            var asset = BuilderUtils.CreateOrLoadAsset<EndingDefinitionSO>(EndingsRoot + id + ".asset");
            asset.endingId = id;
            asset.title = title;
            asset.narrative = narrative;
            asset.type = type;
            asset.priority = priority;
            asset.isFallback = isFallback;
            asset.conditions = conditions != null && conditions.Length > 0 ? conditions : new EventCondition[0];
            EditorUtility.SetDirty(asset);
            return asset;
        }

        private static AudienceSlot Slot(EventDefinitionSO primary, params EventDefinitionSO[] variants)
        {
            return new AudienceSlot { primaryEvent = primary, variants = variants };
        }

        private static DialogueLine Line(string speaker, string text)
        {
            // Resolve o personagem pelo nome (falas de narrador/príncipe ficam sem retrato).
            CharactersByName.TryGetValue(speaker, out CharacterDefinitionSO character);
            return new DialogueLine { speakerName = speaker, speaker = character, text = text };
        }

        private static KingdomEffect Effect(KingdomVariable variable, int delta)
        {
            return new KingdomEffect { variable = variable, delta = delta };
        }

        private static DecisionChoice Choice(string id, string label, string consequence, params KingdomEffect[] effects)
        {
            return new DecisionChoice
            {
                choiceId = id,
                label = label,
                effects = effects,
                consequenceText = consequence
            };
        }

        private static EventCondition Cond(KingdomVariable variable, int min, int max)
        {
            return new EventCondition { variable = variable, minValue = min, maxValue = max };
        }
    }
}
