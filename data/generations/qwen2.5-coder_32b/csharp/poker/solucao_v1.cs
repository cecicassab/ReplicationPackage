public static class Poker
{
    public static IEnumerable<string> BestHands(IEnumerable<string> hands)
    {
        var handRanks = hands.Select(hand => new { Hand = hand, Rank = EvaluateHand(hand) })
                             .OrderByDescending(x => x.Rank)
                             .ToList();

        int bestRank = handRanks.First().Rank;
        return handRanks.Where(x => x.Rank == bestRank).Select(x => x.Hand);
    }

    private static int EvaluateHand(string hand)
    {
        var cards = hand.Split(' ')
                        .Select(card => new { Suit = card[1], Rank = GetRankValue(card[0]) })
                        .OrderByDescending(x => x.Rank)
                        .ToList();

        bool isFlush = cards.DistinctBy(x => x.Suit).Count() == 1;
        bool isStraight = cards.Zip(cards.Skip(1), (a, b) => a.Rank - b.Rank).All(diff => diff == 1);

        if (isStraight && isFlush && cards.First().Rank == 14) return 10; // Royal Flush
        if (isStraight && isFlush) return 9; // Straight Flush
        if (HasOfAKind(cards, 4)) return 8; // Four of a Kind
        if (HasFullHouse(cards)) return 7; // Full House
        if (isFlush) return 6; // Flush
        if (isStraight) return 5; // Straight
        if (HasOfAKind(cards, 3)) return 4; // Three of a Kind
        if (HasTwoPair(cards)) return 3; // Two Pair
        if (HasOfAKind(cards, 2)) return 2; // One Pair
        return 1; // High Card
    }

    private static int GetRankValue(char rankChar)
    {
        return rankChar switch
        {
            '2' => 2,
            '3' => 3,
            '4' => 4,
            '5' => 5,
            '6' => 6,
            '7' => 7,
            '8' => 8,
            '9' => 9,
            'T' => 10,
            'J' => 11,
            'Q' => 12,
            'K' => 13,
            'A' => 14,
            _ => throw new ArgumentException("Invalid rank character")
        };
    }

    private static bool HasOfAKind(List<{ Suit, Rank }> cards, int count)
    {
        return cards.GroupBy(x => x.Rank).Any(g => g.Count() == count);
    }

    private static bool HasFullHouse(List<{ Suit, Rank }> cards)
    {
        return HasOfAKind(cards, 3) && HasOfAKind(cards, 2);
    }

    private static bool HasTwoPair(List<{ Suit, Rank }> cards)
    {
        return cards.GroupBy(x => x.Rank).Count(g => g.Count() == 2) == 2;
    }
}