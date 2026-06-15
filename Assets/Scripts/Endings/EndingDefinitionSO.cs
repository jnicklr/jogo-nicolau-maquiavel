using UnityEngine;
using ThePrince.Events;

namespace ThePrince.Endings
{
    public enum EndingType
    {
        /// <summary>Verificado após cada escolha (ex.: Estabilidade chegando a 0).</summary>
        ImmediateDefeat,

        /// <summary>Verificado ao dormir (checkpoints de derrota do GDD).</summary>
        CheckpointDefeat,

        /// <summary>Final de campanha, avaliado após o último dia.</summary>
        Final,

        /// <summary>Final especial de campanha (avaliado antes dos finais comuns).</summary>
        Special
    }

    /// <summary>
    /// Definição autoral de um final. Designers criam novos finais
    /// via Create > Kingdom > Ending Definition.
    /// </summary>
    [CreateAssetMenu(menuName = "Kingdom/Ending Definition", fileName = "END_New")]
    public class EndingDefinitionSO : ScriptableObject
    {
        public string endingId;
        public string title;

        [TextArea(4, 10)]
        public string narrative;

        public EndingType type;

        [Tooltip("Todas as condições precisam valer. Vazio = sempre elegível.")]
        public EventCondition[] conditions;

        [Tooltip("Menor valor é avaliado primeiro dentro do mesmo grupo.")]
        public int priority;

        [Tooltip("Final padrão caso nenhum outro final de campanha corresponda.")]
        public bool isFallback;
    }
}
