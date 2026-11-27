using System;
using System.Collections.Generic;
using System.Linq;

public static class Poker
{
    public static IEnumerable<string> BestHands(IEnumerable<string> hands)
    {
        var handRanks = hands.Select(hand => EvaluateHand(hand)).ToList();
        var maxRank = handRanks.Max();

        return hands.Where((hand, index) => EvaluateHand(hand) == maxRank);
    }

    private static int EvaluateHand(string hand)
    {
        var cards = hand.Split(' ');
        var ranks = cards.Select(card => card[0]).ToList();
        var suits = cards.Select(card => card[1]).ToList();

        var rankCounts = ranks.GroupBy(r => r).ToDictionary(g => g.Key, g => g.Count());

        bool isFlush = suits.Distinct().Count() == 1;
        bool isStraight = IsStraight(ranks);

        if (isFlush && isStraight)
        {
            if (ranks.Contains('A'))
            {
                return 14; // Royal Flush
            }
            return ranks.Max(r => RankValue(r));
        }

        if (rankCounts.Values.Contains(4))
        {
            return 7; // Four of a Kind
        }

        if (rankCounts.Values.Contains(3) && rankCounts.Values.Contains(2))
        {
            return 6; // Full House
        }

        if (isFlush)
        {
            return 5; // Flush
        }

        if (isStraight)
        {
            return 4; // Straight
        }

        if (rankCounts.Values.Contains(3))
        {
            return 3; // Three of a Kind
        }

        if (rankCounts.Values.Count(x => x == 2) == 2)
        {
            return 2; // Two Pair
        }

        if (rankCounts.Values.Contains(2))
        {
            return 1; // One Pair
        }

        return RankValue(ranks.Max(r => r));
    }

    private static bool IsStraight(List<char> ranks)
    {
        var rankValues = ranks.Select(RankValue).ToList();
        rankValues.Sort();

        if (rankValues.SequenceEqual(new List<int> { 2, 3, 4, 5, 14 }))
        {
            return true; // Ace, 2, 3, 4, 5 (Royal Flush)
        }

        for (int i = 0; i < rankValues.Count - 1; i++)
        {
            if (rankValues[i] + 1 != rankValues[i + 1])
            {
                return false;
            }
        }

        return true;
    }

    private static int RankValue(char rank)
    {
        return rank switch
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
            _ => 0
        };
    }
}