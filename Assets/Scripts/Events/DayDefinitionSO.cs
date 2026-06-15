using System;
using UnityEngine;
using ThePrince.Kingdom;

namespace ThePrince.Events
{
    /// <summary>
    /// Um slot de audiência do dia: evento principal + variantes condicionais.
    /// A primeira variante cujas condições forem atendidas substitui o principal.
    /// </summary>
    [Serializable]
    public class AudienceSlot
    {
        public EventDefinitionSO primaryEvent;

        [Tooltip("Variantes condicionais; a primeira elegível vence.")]
        public EventDefinitionSO[] variants;

        public EventDefinitionSO Resolve(KingdomStateManager state)
        {
            if (variants != null)
            {
                foreach (EventDefinitionSO variant in variants)
                {
                    if (variant != null && EventCondition.AllMet(state, variant.conditions))
                    {
                        return variant;
                    }
                }
            }

            return primaryEvent;
        }
    }

    /// <summary>
    /// Um dia da campanha: título, notificação de abertura e a fila de audiências.
    /// </summary>
    [CreateAssetMenu(menuName = "Kingdom/Day Definition", fileName = "DAY_0_NewDay")]
    public class DayDefinitionSO : ScriptableObject
    {
        public int dayNumber = 1;
        public string dayTitle;

        [TextArea(1, 3)]
        public string introNotification;

        public AudienceSlot[] audiences;
    }
}
