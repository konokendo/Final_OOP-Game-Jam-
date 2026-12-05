using System;

namespace CardDuel
{
    public sealed class Deck
    {
        private readonly Random _rng;

        public Deck(int? seed = null)
        {
            _rng = seed.HasValue ? new Random(seed.Value) : new Random();
        }

        public Card Draw()
        {
            return new Card(_rng.Next(GameRules.MinDamage, GameRules.MaxDamage + 1));
        }
    }
}
