using System;

namespace CardDuel
{
    /// <summary>การ์ด 1 ใบ: ดาเมจคงที่ตั้งแต่ถูกสุ่มออกมา (immutable)</summary>
    public sealed class Card
    {
        public int Damage { get; }
        public int SpCost => GameRules.AttackCost(Damage);

        public Card(int damage)
        {
            Damage = Math.Max(GameRules.MinDamage, Math.Min(GameRules.MaxDamage, damage));
        }
    }
}
