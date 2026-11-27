using System;
using System.Collections.Generic;
using System.Linq;

public static class Poker
{
    public static IEnumerable<string> BestHands(IEnumerable<string> hands)
    {
        var handRanks = hands.Select(hand => EvaluateHand(hand)).ToList();
        var maxRank = handRanks.Max();

        return hands.Where((hand, index) => handRanks[index] == maxRank);
    }

    private static int EvaluateHand(string hand)
    {
        var cards = hand.Split(' ');
        var ranks = cards.Select(card => card[0]).ToList();
        var suits = cards.Select(card => card[1]).ToList();

        var rankCounts = ranks.GroupBy(rank => rank).ToDictionary(group => group.Key, group => group.Count());
        var suitCounts = suits.GroupBy(suit => suit).ToDictionary(group => group.Key, group => group.Count());

        if (suits.All(suit => suitCounts[suit] == 1))
        {
            if (ranks.SequenceEqual(new[] { '2', '3', '4', '5', 'A' }))
            {
                return 9; // Royal Flush
            }
            if (IsStraight(ranks))
            {
                return 8; // Straight Flush
            }
        }

        if (rankCounts.Values.Any(count => count == 4))
        {
            return 7; // Four of a Kind
        }

        if (rankCounts.Values.Any(count => count == 3) && rankCounts.Values.Any(count => count == 2))
        {
            return 6; // Full House
        }

        if (suits.All(suit => suitCounts[suit] == 1) && IsStraight(ranks))
        {
            return 5; // Straight
        }

        if (rankCounts.Values.Any(count => count == 3))
        {
            return 4; // Three of a Kind
        }

        if (rankCounts.Values.Count(count => count == 2) == 2)
        {
            return 3; // Two Pair
        }

        if (rankCounts.Values.Any(count => count == 2))
        {
            return 2; // One Pair
        }

        if (suits.All(suit => suitCounts[suit] == 1))
        {
            return 1; // High Card
        }

        return 0; // Invalid hand
    }

    private static bool IsStraight(List<char> ranks)
    {
        var rankValues = ranks.Select(rank => rank switch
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
        }).ToList();

        rankValues.Sort();

        for (int i = 0; i < rankValues.Count - 1; i++)
        {
            if (rankValues[i] + 1 != rankValues[i + 1])
            {
                return false;
            }
        }

        return true;
    }
}