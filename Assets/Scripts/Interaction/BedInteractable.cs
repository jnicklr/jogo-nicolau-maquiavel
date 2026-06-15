using System;
using UnityEngine;

namespace ThePrince.Interaction
{
    /// <summary>
    /// A cama do príncipe. Dormir só é permitido depois que todas as
    /// audiências do dia foram resolvidas.
    /// </summary>
    public class BedInteractable : Interactable
    {
        [TextArea(1, 2)]
        public string blockedMessage = "Ainda há audiências aguardando no salão do trono.";

        public bool SleepAllowed { get; set; }

        public event Action SleepRequested;
        public event Action<string> SleepBlocked;

        public override string GetPrompt()
        {
            return SleepAllowed ? "Dormir" : "Dormir (há audiências pendentes)";
        }

        protected override void OnInteract()
        {
            if (SleepAllowed)
            {
                SleepRequested?.Invoke();
            }
            else
            {
                SleepBlocked?.Invoke(blockedMessage);
            }
        }
    }
}
