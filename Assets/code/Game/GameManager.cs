using System;
using System.Collections;
using UnityEngine;

namespace CardDuel
{
    /// <summary>
    /// ควบคุมลำดับเกม: เริ่มเทิร์น (+SP) -> เฟสใช้การ์ด -> จบเทิร์น -> สลับฝั่ง
    /// เมื่อมีการโจมตีจะถามฝั่งรับว่าหลบหรือรับ และจบเกมเมื่อ HP ฝ่ายใดหมด
    /// ไม่รู้จัก UI เลย แค่ยิง event ให้คนอื่นมาฟัง
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        private const float ActionPause = 0.5f;

        public HumanPlayer Human { get; private set; }
        public BotPlayer Bot { get; private set; }
        public Combatant CurrentTurn { get; private set; }
        public Combatant Winner { get; private set; }

        public event Action GameStarted;
        public event Action<Combatant> TurnStarted;
        public event Action<Combatant> GameOver;
        public event Action<string> Log;

        private void Awake()
        {
            var deck = new Deck();
            Human = new HumanPlayer("You", deck);
            Bot = new BotPlayer("Bot", deck, new AggressiveBotStrategy());
            Human.Opponent = Bot;
            Bot.Opponent = Human;
        }

        public void StartGame()
        {
            StopAllCoroutines();
            Winner = null;
            Human.ResetForNewGame();
            Bot.ResetForNewGame();
            GameStarted?.Invoke();
            StartCoroutine(GameLoop());
        }

        private IEnumerator GameLoop()
        {
            CurrentTurn = Human;   // ผู้เล่นเริ่มก่อน

            while (true)
            {
                Combatant actor = CurrentTurn;
                Combatant target = actor.Opponent;

                // 1) เริ่มเทิร์น +4 SP
                actor.GainTurnSp();
                TurnStarted?.Invoke(actor);
                Say("--- " + actor.Name + " turn (+" + GameRules.SpPerTurn + " SP) ---");

                // 2) เฟสใช้การ์ด: ทำกี่ครั้งก็ได้จนกว่าจะเลือกจบเทิร์น
                bool turnEnded = false;
                while (!turnEnded)
                {
                    TurnAction action = default(TurnAction);
                    yield return actor.ChooseAction(a => action = a);

                    switch (action.Type)
                    {
                        case ActionType.PlayCard:
                            if (!actor.TryPlayCard(action.Card))
                            {
                                Say("Invalid card play.");
                                break;
                            }
                            yield return ResolveAttack(actor, target, action.Card);
                            if (target.IsDead)
                            {
                                Winner = actor;
                                Say(actor.Name + " wins!");
                                GameOver?.Invoke(actor);
                                yield break;
                            }
                            break;

                        case ActionType.DrawCard:
                            if (actor.TryDrawCard()) Say(actor.Name + " draws a card (-" + GameRules.DrawCost + " SP).");
                            else Say("Not enough SP to draw.");
                            break;

                        case ActionType.EndTurn:
                            turnEnded = true;
                            break;
                    }
                }

                // 3) จบเทิร์น
                Say(actor.Name + " ends the turn.");
                CurrentTurn = target;
            }
        }

        private IEnumerator ResolveAttack(Combatant attacker, Combatant defender, Card card)
        {
            Say(attacker.Name + " attacks with " + card.Damage + " DMG (-" + card.SpCost + " SP).");

            DefenseChoice choice = DefenseChoice.TakeDamage;
            yield return defender.ChooseDefense(card, c => choice = c);

            int dodgeCost = GameRules.DodgeCost(card.Damage);
            if (choice == DefenseChoice.Dodge && defender.TrySpend(dodgeCost))
            {
                Say(defender.Name + " dodges! (-" + dodgeCost + " SP)");
            }
            else
            {
                if (choice == DefenseChoice.Dodge) Say(defender.Name + " lacks SP to dodge.");
                defender.TakeDamage(card.Damage);
                Say(defender.Name + " takes " + card.Damage + " damage.");
            }

            yield return new WaitForSeconds(ActionPause);
        }

        private void Say(string message)
        {
            Log?.Invoke(message);
        }
    }
}
