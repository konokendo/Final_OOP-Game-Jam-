namespace CardDuel
{
    /// <summary>
    /// บอทสายรุก: ถ้ามีใบที่ฆ่าได้ก็ตีเลย ไม่งั้นตีใบแรงสุดที่ยังเหลือ SP สำรองไว้หลบ
    /// ถ้าไม่มีใบให้ตีและมือไม่เต็มก็จั่ว ไม่งั้นจบเทิร์น
    /// </summary>
    public sealed class AggressiveBotStrategy : IBotStrategy
    {
        private const int SpReserveForDodge = 2;

        public TurnAction DecideAction(Combatant self)
        {
            Combatant enemy = self.Opponent;
            Card lethal = null;
            Card best = null;

            foreach (Card card in self.Hand.Cards)
            {
                if (!self.CanAfford(card.SpCost)) continue;

                if (enemy != null && card.Damage >= enemy.Hp &&
                    (lethal == null || card.Damage > lethal.Damage))
                {
                    lethal = card;
                }

                bool keepsReserve = self.Sp - card.SpCost >= SpReserveForDodge;
                if (keepsReserve && (best == null || card.Damage > best.Damage))
                {
                    best = card;
                }
            }

            if (lethal != null) return TurnAction.Play(lethal);
            if (best != null) return TurnAction.Play(best);

            if (self.Hand.Count < GameRules.StartingHandSize &&
                self.Sp - GameRules.DrawCost >= SpReserveForDodge)
            {
                return TurnAction.Draw();
            }

            return TurnAction.End();
        }

        public DefenseChoice DecideDefense(Combatant self, Card incoming)
        {
            int cost = GameRules.DodgeCost(incoming.Damage);
            if (!self.CanAfford(cost)) return DefenseChoice.TakeDamage;
            if (incoming.Damage >= self.Hp) return DefenseChoice.Dodge;   // กันตาย
            if (incoming.Damage >= 5) return DefenseChoice.Dodge;         // ใบแรง หลบ
            return DefenseChoice.TakeDamage;
        }
    }
}
