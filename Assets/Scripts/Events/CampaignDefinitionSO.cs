using UnityEngine;
using ThePrince.Endings;

namespace ThePrince.Events
{
    /// <summary>
    /// A campanha completa: a sequência de dias e o conjunto de finais possíveis.
    /// </summary>
    [CreateAssetMenu(menuName = "Kingdom/Campaign Definition", fileName = "Campaign")]
    public class CampaignDefinitionSO : ScriptableObject
    {
        public DayDefinitionSO[] days;
        public EndingDefinitionSO[] endings;
    }
}
