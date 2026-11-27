public static class Poker
{
    public static IEnumerable<string> BestHands(IEnumerable<string> hands)
    {
        var rankedHands = hands.Select(hand =>
        {
            var cards = hand.Split(' ').Select(card => new Card(card)).ToList();
            return new RankedHand(cards);
        }).ToList();

        var bestRank = rankedHands.Max(rh => rh.Rank);
        return rankedHands.Where(rh => rh.Rank == bestRank).Select(rh => rh.HandString);
    }

    private class Card
    {
        public Card(string cardString)
        {
            Rank = cardString[0];
            Suit = cardString[1];
        }

        public char Rank { get; }
        public char Suit { get; }
    }

    private class RankedHand
    {
        public RankedHand(List<Card> cards)
        {
            HandString = string.Join(" ", cards.Select(c => $"{c.Rank}{c.Suit}"));
            Cards = cards;
            Rank = EvaluateHandRank();
        }

        public int Rank { get; }
        public string HandString { get; }
        private List<Card> Cards { get; }

        private int EvaluateHandRank()
        {
            // Implement hand ranking logic here
            // ...
            return 0; // Placeholder, replace with actual ranking logic
        }
    }
}