namespace CardDuel
{
    public enum ActionType { EndTurn, PlayCard, DrawCard }

    public enum DefenseChoice { TakeDamage, Dodge }

    /// <summary>สิ่งที่ผู้เล่นเลือกทำในเฟสใช้การ์ด</summary>
    public readonly struct TurnAction
    {
        public ActionType Type { get; }
        public Card Card { get; }

        private TurnAction(ActionType type, Card card)
        {
            Type = type;
            Card = card;
        }

        public static TurnAction Play(Card card) { return new TurnAction(ActionType.PlayCard, card); }
        public static TurnAction Draw() { return new TurnAction(ActionType.DrawCard, null); }
        public static TurnAction End() { return new TurnAction(ActionType.EndTurn, null); }
    }
}
