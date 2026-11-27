public static class Poker
{
    public static IEnumerable<string> BestHands(IEnumerable<string> hands)
    {
        var rankedHands = hands.Select(hand =>
        {
            var cards = hand.Split(' ').Select(card => new Card(card)).ToList();
            return (Rank: GetHandRank(cards), Hand: hand);
        }).ToList();

        var bestRank = rankedHands.Max(rh => rh.Rank);
        return rankedHands.Where(rh => rh.Rank == bestRank).Select(rh => rh.Hand);
    }

    private static int GetHandRank(List<Card> cards)
    {
        cards.Sort(); // Sort by rank

        if (IsRoyalFlush(cards)) return 10;
        if (IsStraightFlush(cards)) return 9;
        if (IsFourOfAKind(cards)) return 8;
        if (IsFullHouse(cards)) return 7;
        if (IsFlush(cards)) return 6;
        if (IsStraight(cards)) return 5;
        if (IsThreeOfAKind(cards)) return 4;
        if (IsTwoPair(cards)) return 3;
        if (IsOnePair(cards)) return 2;
        return 1; // High Card
    }

    // ... (Implement helper methods for hand evaluation: IsRoyalFlush, IsStraightFlush, IsFourOfAKind, etc.)
}

public class Card : IComparable<Card>
{
    public char Rank { get; }
    public char Suit { get; }

    public Card(string card)
    {
        Rank = card[0];
        Suit = card[1];
    }

    public int CompareTo(Card other)
    {
        // Implement comparison logic based on rank (Ace high)
        // ...
    }
}