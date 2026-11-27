using System.Security.Cryptography;
using System.Text;
using System.Diagnostics;
using System.Numerics;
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

        bool isFlush = suitCounts.Values.All(count => count == 5);
        bool isStraight = IsStraight(ranks);

        if (isFlush && isStraight)
        {
            return 8; // Royal Flush or Straight Flush
        }

        if (rankCounts.Values.Any(count => count == 4))
        {
            return 7; // Four of a Kind
        }

        if (rankCounts.Values.Any(count => count == 3) && rankCounts.Values.Any(count => count == 2))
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

        if (rankCounts.Values.Any(count => count == 3))
        {
            return 3; // Three of a Kind
        }

        if (rankCounts.Values.Count(count => count == 2) == 2)
        {
            return 2; // Two Pair
        }

        if (rankCounts.Values.Any(count => count == 2))
        {
            return 1; // One Pair
        }

        return 0; // High Card
    }

    private static bool IsStraight(List<char> ranks)
    {
        var rankValues = ranks.Select(rank => rank == 'A' ? 14 : rank - '2').OrderByDescending(value => value).ToList();
        return rankValues.SequenceEqual(Enumerable.Range(rankValues[0], 5)) || rankValues.SequenceEqual(new[] { 14, 5, 4, 3, 2 });
    }
}