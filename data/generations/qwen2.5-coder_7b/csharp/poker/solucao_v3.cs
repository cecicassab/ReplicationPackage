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

        if (IsRoyalFlush(ranks, suits)) return 10;
        if (IsStraightFlush(ranks, suits)) return 9;
        if (IsFourOfAKind(ranks)) return 8;
        if (IsFullHouse(ranks)) return 7;
        if (IsFlush(suits)) return 6;
        if (IsStraight(ranks)) return 5;
        if (IsThreeOfAKind(ranks)) return 4;
        if (IsTwoPair(ranks)) return 3;
        if (IsOnePair(ranks)) return 2;
        if (IsHighCard(ranks)) return 1;

        return 0;
    }

    private static bool IsRoyalFlush(List<char> ranks, List<char> suits)
    {
        return IsStraightFlush(ranks, suits) && ranks.Contains('T') && ranks.Contains('J') && ranks.Contains('Q') && ranks.Contains('K') && ranks.Contains('A');
    }

    private static bool IsStraightFlush(List<char> ranks, List<char> suits)
    {
        return IsFlush(suits) && IsStraight(ranks);
    }

    private static bool IsFourOfAKind(List<char> ranks)
    {
        var rankCounts = ranks.GroupBy(rank => rank).ToDictionary(group => group.Key, group => group.Count());
        return rankCounts.Any(count => count.Value == 4);
    }

    private static bool IsFullHouse(List<char> ranks)
    {
        var rankCounts = ranks.GroupBy(rank => rank).ToDictionary(group => group.Key, group => group.Count());
        return rankCounts.Any(count => count.Value == 3) && rankCounts.Any(count => count.Value == 2);
    }

    private static bool IsFlush(List<char> suits)
    {
        return suits.Distinct().Count() == 1;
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

    private static bool IsThreeOfAKind(List<char> ranks)
    {
        var rankCounts = ranks.GroupBy(rank => rank).ToDictionary(group => group.Key, group => group.Count());
        return rankCounts.Any(count => count.Value == 3);
    }

    private static bool IsTwoPair(List<char> ranks)
    {
        var rankCounts = ranks.GroupBy(rank => rank).ToDictionary(group => group.Key, group => group.Count());
        return rankCounts.Count(count => count.Value == 2) == 2;
    }

    private static bool IsOnePair(List<char> ranks)
    {
        var rankCounts = ranks.GroupBy(rank => rank).ToDictionary(group => group.Key, group => group.Count());
        return rankCounts.Any(count => count.Value == 2);
    }

    private static bool IsHighCard(List<char> ranks)
    {
        return true;
    }
}