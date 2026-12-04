using System.Collections.Generic;

namespace CardDuel
{
    /// <summary>บอทสายมั่ว: สุ่มเลือกทุกอย่าง เหมาะเป็นโหมดง่าย</summary>
    public sealed class RandomBotStrategy : IBotStrategy
    {
        private readonly System.Random _rng = new System.Random();

        public TurnAction DecideAction(Combatant self)
        {
            var playable = new List<Card>();
            foreach (Card card in self.Hand.Cards)
            {
                if (self.CanAfford(card.SpCost)) playable.Add(card);
            }

            int roll = _rng.Next(100);
            if (playable.Count > 0 && roll < 60) return TurnAction.Play(playable[_rng.Next(playable.Count)]);
            if (self.CanAfford(GameRules.DrawCost) && roll < 80) return TurnAction.Draw();
            return TurnAction.End();
        }

        public DefenseChoice DecideDefense(Combatant self, Card incoming)
        {
            if (!self.CanAfford(GameRules.DodgeCost(incoming.Damage))) return DefenseChoice.TakeDamage;
            return _rng.Next(2) == 0 ? DefenseChoice.Dodge : DefenseChoice.TakeDamage;
        }
    }
}
