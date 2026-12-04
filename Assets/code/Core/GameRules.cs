namespace CardDuel
{
    /// <summary>
    /// ค่าคงที่และกติกาทั้งหมดของเกม รวมไว้ที่เดียว แก้บาลานซ์ได้จากไฟล์นี้ไฟล์เดียว
    /// </summary>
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

        /// <summary>SP ที่ใช้โจมตี: 1-3 = 1, 4-6 = 2, 7-9 = 3, 10 = 4</summary>
        public static int AttackCost(int damage)
        {
            if (damage <= 3) return 1;
            if (damage <= 6) return 2;
            if (damage <= 9) return 3;
            return 4;
        }

        /// <summary>
        /// SP ที่ใช้หลบ: 1-4 = 1, 4-8 = 2, 9-10 = 3
        /// (ดาเมจ 4 คาบเกี่ยวสองช่วงในโจทย์ ที่นี่ถือเป็นช่วงแรก = 1 SP)
        /// </summary>
        public static int DodgeCost(int damage)
        {
            if (damage <= 4) return 1;
            if (damage <= 8) return 2;
            return 3;
        }
    }
}
