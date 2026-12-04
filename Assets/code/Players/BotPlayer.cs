using System;
using System.Collections;
using UnityEngine;

namespace CardDuel
{
    /// <summary>บอทคู่ต่อสู้: มือและกติกาเหมือนผู้เล่นทุกอย่าง ต่างแค่ตัดสินใจผ่าน IBotStrategy</summary>
    public sealed class BotPlayer : Combatant
    {
        private readonly IBotStrategy _strategy;
        private readonly float _thinkSeconds;

        public BotPlayer(string name, Deck deck, IBotStrategy strategy, float thinkSeconds = 0.9f)
            : base(name, deck)
        {
            _strategy = strategy;
            _thinkSeconds = thinkSeconds;
        }

        public override IEnumerator ChooseAction(Action<TurnAction> onChosen)
        {
            yield return new WaitForSeconds(_thinkSeconds);
            onChosen(_strategy.DecideAction(this));
        }

        public override IEnumerator ChooseDefense(Card incoming, Action<DefenseChoice> onChosen)
        {
            yield return new WaitForSeconds(_thinkSeconds * 0.6f);
            onChosen(_strategy.DecideDefense(this, incoming));
        }
    }
}
