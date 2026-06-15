using System.Collections.Generic;
using ThePrince.Events;
using ThePrince.Kingdom;

namespace ThePrince.Endings
{
    /// <summary>
    /// Avalia os finais possíveis contra o estado atual do reino.
    /// Derrotas imediatas após cada escolha; checkpoints ao dormir;
    /// finais de campanha após o último dia (sempre há um, via fallback).
    /// </summary>
    public static class EndingEvaluator
    {
        public static EndingDefinitionSO CheckImmediateDefeat(KingdomStateManager state, IReadOnlyList<EndingDefinitionSO> endings)
        {
            return FirstMatch(state, endings, EndingType.ImmediateDefeat);
        }

        public static EndingDefinitionSO CheckCheckpointDefeat(KingdomStateManager state, IReadOnlyList<EndingDefinitionSO> endings)
        {
            EndingDefinitionSO immediate = FirstMatch(state, endings, EndingType.ImmediateDefeat);
            if (immediate != null)
            {
                return immediate;
            }

            return FirstMatch(state, endings, EndingType.CheckpointDefeat);
        }

        public static EndingDefinitionSO EvaluateCampaignEnding(KingdomStateManager state, IReadOnlyList<EndingDefinitionSO> endings)
        {
            EndingDefinitionSO result = FirstMatch(state, endings, EndingType.Special, EndingType.Final);
            if (result != null)
            {
                return result;
            }

            // Garantia extra: se nada corresponder (não deveria acontecer com um
            // fallback configurado), retorna o final marcado como fallback.
            if (endings != null)
            {
                foreach (EndingDefinitionSO ending in endings)
                {
                    if (ending != null && ending.isFallback)
                    {
                        return ending;
                    }
                }
            }

            return null;
        }

        private static EndingDefinitionSO FirstMatch(KingdomStateManager state, IReadOnlyList<EndingDefinitionSO> endings, params EndingType[] types)
        {
            if (endings == null)
            {
                return null;
            }

            var candidates = new List<EndingDefinitionSO>();
            foreach (EndingDefinitionSO ending in endings)
            {
                if (ending == null)
                {
                    continue;
                }

                foreach (EndingType type in types)
                {
                    if (ending.type == type)
                    {
                        candidates.Add(ending);
                        break;
                    }
                }
            }

            candidates.Sort((a, b) => a.priority.CompareTo(b.priority));

            foreach (EndingDefinitionSO candidate in candidates)
            {
                if (EventCondition.AllMet(state, candidate.conditions))
                {
                    return candidate;
                }
            }

            return null;
        }
    }
}
