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
            Rank = CalculateRank();
        }

        public string HandString { get; }
        public List<Card> Cards { get; }
        public int Rank { get; }

        private int CalculateRank()
        {
            // Implement logic to determine hand rank based on card values and suits
            // ... (This part requires detailed poker hand evaluation logic)
            return 0; // Placeholder, replace with actual rank calculation
        }
    }
}