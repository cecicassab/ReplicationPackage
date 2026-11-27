public static class Poker
{
    public static IEnumerable<string> BestHands(IEnumerable<string> hands)
    {
        var rankedHands = hands.Select(hand =>
        {
            var cards = hand.Split(' ').Select(card =>
            {
                var rank = card[0];
                var suit = card[1];
                return new Card(rank, suit);
            }).ToList();

            return new RankedHand(cards);
        }).ToList();

        return rankedHands.Where(hand => hand.Rank == rankedHands.Max(h => h.Rank)).Select(hand => hand.HandString);
    }

    private class Card
    {
        public char Rank { get; }
        public char Suit { get; }

        public Card(char rank, char suit)
        {
            Rank = rank;
            Suit = suit;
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
            HandString = string.Join(" ", cards.Select(c => $"{c.Rank}{c.Suit}"));
        }
    }
}