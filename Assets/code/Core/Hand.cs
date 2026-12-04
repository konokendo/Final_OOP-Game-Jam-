using System.Collections.Generic;

namespace CardDuel
{
    /// <summary>การ์ดบนมือ ภายนอกอ่านได้อย่างเดียว แก้ไขผ่านเมธอดเท่านั้น (encapsulation)</summary>
    public sealed class Hand
    {
        private readonly List<Card> _cards = new List<Card>();

        public IReadOnlyList<Card> Cards => _cards;
        public int Count => _cards.Count;

        public void Add(Card card) { _cards.Add(card); }
        public bool Remove(Card card) { return _cards.Remove(card); }
        public bool Contains(Card card) { return _cards.Contains(card); }
        public void Clear() { _cards.Clear(); }
    }
}
