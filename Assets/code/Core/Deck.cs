using System;

namespace CardDuel
{
    /// <summary>กองการ์ดที่สุ่มไม่มีวันหมด: จั่วทีไรได้การ์ดใหม่ดาเมจ 1-10</summary>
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
