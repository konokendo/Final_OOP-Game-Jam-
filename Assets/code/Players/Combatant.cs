using System;
using System.Collections;

namespace CardDuel
{
    public abstract class Combatant
    {
        private readonly Deck _deck;

        public string Name { get; }
        public int Hp { get; private set; }
        public int Sp { get; private set; }
        public Hand Hand { get; } = new Hand();
        public Combatant Opponent { get; set; }
        public bool IsDead => Hp <= 0;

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

        public abstract IEnumerator ChooseAction(Action<TurnAction> onChosen);

        public abstract IEnumerator ChooseDefense(Card incoming, Action<DefenseChoice> onChosen);

        private void NotifyChanged()
        {
            Changed?.Invoke(this);
        }
    }
}
