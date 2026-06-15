using System;

namespace ThePrince.Kingdom
{
    /// <summary>
    /// Um delta aplicado a uma variável do principado por uma escolha do jogador.
    /// </summary>
    [Serializable]
    public class KingdomEffect
    {
        public KingdomVariable variable;
        public int delta;
    }
}
