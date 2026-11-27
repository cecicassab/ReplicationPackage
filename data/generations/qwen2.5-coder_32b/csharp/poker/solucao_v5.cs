public static class Poker
{
    public static IEnumerable<string> BestHands(IEnumerable<string> hands)
    {
        var handRanks = new Dictionary<string, int>
        {
            { "High Card", 1 },
            { "One Pair", 2 },
            { "Two Pairs", 3 },
            { "Three of a Kind", 4 },
            { "Straight", 5 },
            { "Flush", 6 },
            { "Full House", 7 },
            { "Four of a Kind", 8 },
            { "Straight Flush", 9 },
            { "Royal Flush", 10 }
        };

        var bestHands = new List<string>();
        int bestRank = 0;

        foreach (var hand in hands)
        {
            int rank = EvaluateHand(hand);
            if (rank > bestRank)
            {
                bestRank = rank;
                bestHands.Clear();
                bestHands.Add(hand);
            }
            else if (rank == bestRank)
            {
                bestHands.Add(hand);
            }
        }

        return bestHands;
    }

    private static int EvaluateHand(string hand)
    {
        // Simplified evaluation for demonstration purposes
        // In a real implementation, you would parse the hand, count card occurrences,
        // check for straights, flushes, etc., and return the appropriate rank.
        return 1; // Default to High Card
    }
}