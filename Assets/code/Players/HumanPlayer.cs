using System;
using System.Collections;
using UnityEngine;

namespace CardDuel
{
    /// <summary>ผู้เล่นที่เป็นคน: หยุดรอจน UI ส่งคำตอบเข้ามาทาง SubmitAction / SubmitDefense</summary>
    public sealed class HumanPlayer : Combatant
    {
        private TurnAction? _pendingAction;
        private DefenseChoice? _pendingDefense;

        public bool IsWaitingForAction { get; private set; }
        public bool IsWaitingForDefense { get; private set; }

        public event Action ActionRequested;
        public event Action<Card> DefenseRequested;
        public event Action InputClosed;

        public HumanPlayer(string name, Deck deck) : base(name, deck) { }

        public override IEnumerator ChooseAction(Action<TurnAction> onChosen)
        {
            _pendingAction = null;
            IsWaitingForAction = true;
            ActionRequested?.Invoke();

            yield return new WaitUntil(() => _pendingAction.HasValue);

            TurnAction chosen = _pendingAction.Value;
            IsWaitingForAction = false;
            InputClosed?.Invoke();
            onChosen(chosen);
        }

        public override IEnumerator ChooseDefense(Card incoming, Action<DefenseChoice> onChosen)
        {
            _pendingDefense = null;
            IsWaitingForDefense = true;
            DefenseRequested?.Invoke(incoming);

            yield return new WaitUntil(() => _pendingDefense.HasValue);

            DefenseChoice chosen = _pendingDefense.Value;
            IsWaitingForDefense = false;
            InputClosed?.Invoke();
            onChosen(chosen);
        }

        public void SubmitAction(TurnAction action)
        {
            if (IsWaitingForAction && !_pendingAction.HasValue) _pendingAction = action;
        }

        public void SubmitDefense(DefenseChoice choice)
        {
            if (IsWaitingForDefense && !_pendingDefense.HasValue) _pendingDefense = choice;
        }

        protected override void OnReset()
        {
            _pendingAction = null;
            _pendingDefense = null;
            IsWaitingForAction = false;
            IsWaitingForDefense = false;
            InputClosed?.Invoke();
        }
    }
}
