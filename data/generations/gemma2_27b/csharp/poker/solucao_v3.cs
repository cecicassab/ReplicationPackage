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
        return rankedHands.Where(rh => rh.Rank == bestRank).Select(rh => rh.HandString).ToList();
    }

    private class Card
    {
        public char Suit { get; }
        public int Rank { get; }

        public Card(string cardString)
        {
            Suit = cardString[cardString.Length - 1];
            Rank = cardString.Substring(0, cardString.Length - 1) switch
            {
                "T" => 10,
                "J" => 11,
                "Q" => 12,
                "K" => 13,
                "A" => 14,
                _ => int.Parse(cardString.Substring(0, cardString.Length - 1))
            };
        }
    }

    private class RankedHand
    {
        public int Rank { get; }
        public string HandString { get; }

        public RankedHand(List<Card> cards)
        {
            // Implement hand ranking logic here
            // ...
            HandString = string.Join(" ", cards.Select(c => c.ToString()));
        }
    }
}