namespace CardDuel
{
    public interface IBotStrategy
    {
        TurnAction DecideAction(Combatant self);
        DefenseChoice DecideDefense(Combatant self, Card incoming);
    }
}
