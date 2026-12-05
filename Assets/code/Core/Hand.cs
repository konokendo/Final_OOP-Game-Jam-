using System.Collections.Generic;

namespace CardDuel
{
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
