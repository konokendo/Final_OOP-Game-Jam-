using System;

namespace CardDuel
{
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
