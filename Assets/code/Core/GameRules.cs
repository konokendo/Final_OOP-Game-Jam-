namespace CardDuel
{
    public static class GameRules
    {
        public const int MaxHp = 10;
        public const int MaxSp = 10;
        public const int StartingSp = 10;
        public const int SpPerTurn = 4;
        public const int StartingHandSize = 3;
        public const int DrawCost = 1;
        public const int MinDamage = 1;
        public const int MaxDamage = 10;

        public static int AttackCost(int damage)
        {
            if (damage <= 3) return 1;
            if (damage <= 6) return 2;
            if (damage <= 9) return 3;
            return 4;
        }

        public static int DodgeCost(int damage)
        {
            if (damage <= 4) return 1;
            if (damage <= 8) return 2;
            return 3;
        }
    }
}
