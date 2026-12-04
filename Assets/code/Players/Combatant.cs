using System;
using System.Collections;

namespace CardDuel
{
    /// <summary>
    /// คลาสแม่ (abstract) ของผู้เล่นทุกคน เก็บ HP / SP / มือ และกติกาการใช้ทรัพยากร
    /// ส่วนที่ต่างกันคือ "ใครเป็นคนตัดสินใจ" จึงเป็น abstract ให้ลูกไปเขียนเอง (polymorphism)
    ///   HumanPlayer = รอปุ่มจาก UI, BotPlayer = ถามสมองบอท (IBotStrategy)
    /// </summary>
    public abstract class Combatant
    {
        private readonly Deck _deck;

        public string Name { get; }
        public int Hp { get; private set; }
        public int Sp { get; private set; }
        public Hand Hand { get; } = new Hand();
        public Combatant Opponent { get; set; }
        public bool IsDead => Hp <= 0;

        /// <summary>ยิงทุกครั้งที่ค่าเปลี่ยน (Observer) ให้ UI มาฟังแทนการวนถาม</summary>
        public event Action<Combatant> Changed;

        protected Combatant(string name, Deck deck)
        {
            Name = name;
            _deck = deck;
        }

        public void ResetForNewGame()
        {
            Hp = GameRules.MaxHp;
            Sp = GameRules.StartingSp;
            Hand.Clear();
            for (int i = 0; i < GameRules.StartingHandSize; i++) Hand.Add(_deck.Draw());
            OnReset();
            NotifyChanged();
        }

        /// <summary>จุดให้คลาสลูกเสริมตอนรีเซ็ต (Template Method)</summary>
        protected virtual void OnReset() { }

        public void GainTurnSp()
        {
            Sp = Math.Min(GameRules.MaxSp, Sp + GameRules.SpPerTurn);
            NotifyChanged();
        }

        public bool CanAfford(int cost) { return cost >= 0 && Sp >= cost; }

        public bool TrySpend(int cost)
        {
            if (!CanAfford(cost)) return false;
            Sp -= cost;
            NotifyChanged();
            return true;
        }

        public bool TryDrawCard()
        {
            if (!TrySpend(GameRules.DrawCost)) return false;
            Hand.Add(_deck.Draw());
            NotifyChanged();
            return true;
        }

        /// <summary>ใช้การ์ด: ต้องมีในมือและ SP พอ สำเร็จแล้วจ่าย SP และเอาการ์ดออกจากมือ</summary>
        public bool TryPlayCard(Card card)
        {
            if (card == null || !Hand.Contains(card) || !CanAfford(card.SpCost)) return false;
            Sp -= card.SpCost;
            Hand.Remove(card);
            NotifyChanged();
            return true;
        }

        public void TakeDamage(int amount)
        {
            Hp = Math.Max(0, Hp - Math.Max(0, amount));
            NotifyChanged();
        }

        /// <summary>เฟสใช้การ์ด: เลือก 1 การกระทำ (เรียกซ้ำจนกว่าจะเลือกจบเทิร์น)</summary>
        public abstract IEnumerator ChooseAction(Action<TurnAction> onChosen);

        /// <summary>ถูกโจมตี: เลือกหลบหรือรับดาเมจ</summary>
        public abstract IEnumerator ChooseDefense(Card incoming, Action<DefenseChoice> onChosen);

        private void NotifyChanged()
        {
            Changed?.Invoke(this);
        }
    }
}
