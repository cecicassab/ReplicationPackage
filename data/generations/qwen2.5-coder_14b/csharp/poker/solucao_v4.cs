using System;
using System.Collections.Generic;
using System.Linq;

public static class Poker
{
    public static IEnumerable<string> BestHands(IEnumerable<string> hands)
    {
        var handRanks = new Dictionary<string, int>
        {
            { "High Card", 1 },
            { "One Pair", 2 },
            { "Two Pair", 3 },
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
                bestHands.Clear();
                bestHands.Add(hand);
                bestRank = rank;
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
        // Implement the logic to evaluate the rank of a poker hand
        // This is a placeholder implementation
        return 1; // Return a rank for the hand
    }
}