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

        Func<string, int> rankHand = hand =>
        {
            var cards = hand.Split(' ');
            var ranks = cards.Select(c => c[0]).OrderByDescending(r => r).ToList();
            var suits = cards.Select(c => c[1]).ToList();

            bool isFlush = suits.Distinct().Count() == 1;
            bool isStraight = ranks.SequenceEqual("9TJQKA".ToCharArray()) || ranks.SequenceEqual("2345A".ToCharArray()) || ranks.Distinct().Count() == 5;

            if (isFlush && isStraight && ranks.SequenceEqual("9TJQKA".ToCharArray()))
                return handRanks["Royal Flush"];
            if (isFlush && isStraight)
                return handRanks["Straight Flush"];
            if (ranks.GroupBy(r => r).Any(g => g.Count() == 4))
                return handRanks["Four of a Kind"];
            if (ranks.GroupBy(r => r).OrderByDescending(g => g.Count()).Select(g => g.Count()).SequenceEqual(new[] { 3, 2 }))
                return handRanks["Full House"];
            if (isFlush)
                return handRanks["Flush"];
            if (isStraight)
                return handRanks["Straight"];
            if (ranks.GroupBy(r => r).Any(g => g.Count() == 3))
                return handRanks["Three of a Kind"];
            if (ranks.GroupBy(r => r).OrderByDescending(g => g.Count()).Select(g => g.Count()).SequenceEqual(new[] { 2, 2, 1 }))
                return handRanks["Two Pair"];
            if (ranks.GroupBy(r => r).Any(g => g.Count() == 2))
                return handRanks["One Pair"];
            return handRanks["High Card"];
        };

        var rankedHands = hands.Select(hand => new { Hand = hand, Rank = rankHand(hand) }).ToList();
        int maxRank = rankedHands.Max(h => h.Rank);
        return rankedHands.Where(h => h.Rank == maxRank).Select(h => h.Hand);
    }
}