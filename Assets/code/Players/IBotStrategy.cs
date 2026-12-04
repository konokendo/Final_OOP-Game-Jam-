namespace CardDuel
{
    /// <summary>
    /// "สมอง" ของบอท แยกออกจาก BotPlayer เพื่อสลับความฉลาดได้โดยไม่แก้คลาสบอท (Strategy pattern)
    /// </summary>
    public interface IBotStrategy
    {
        TurnAction DecideAction(Combatant self);
        DefenseChoice DecideDefense(Combatant self, Card incoming);
    }
}
