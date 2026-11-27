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
            var ranks = cards.Select(c => c[0]).OrderByDescending(c => "23456789TJQKA".IndexOf(c)).ToList();
            var suits = cards.Select(c => c[1]).ToList();

            bool isFlush = suits.Distinct().Count() == 1;
            bool isStraight = ranks.SequenceEqual("23456".Select(c => c)) || ranks.SequenceEqual("TJQKA".Select(c => c)) || Enumerable.Range(0, 5).All(i => ranks[i] == (char)(ranks[0] - i));

            if (isFlush && isStraight)
            {
                return ranks.SequenceEqual("TJQKA".Select(c => c)) ? handRanks["Royal Flush"] : handRanks["Straight Flush"];
            }

            var rankCounts = ranks.GroupBy(c => c).ToDictionary(g => g.Key, g => g.Count());

            if (rankCounts.Values.Max() == 4)
            {
                return handRanks["Four of a Kind"];
            }
            else if (rankCounts.Values.Max() == 3 && rankCounts.Values.Min() == 2)
            {
                return handRanks["Full House"];
            }
            else if (isFlush)
            {
                return handRanks["Flush"];
            }
            else if (isStraight)
            {
                return handRanks["Straight"];
            }
            else if (rankCounts.Values.Max() == 3)
            {
                return handRanks["Three of a Kind"];
            }
            else if (rankCounts.Values.Count(v => v == 2) == 2)
            {
                return handRanks["Two Pair"];
            }
            else if (rankCounts.Values.Max() == 2)
            {
                return handRanks["One Pair"];
            }
            else
            {
                return handRanks["High Card"];
            }
        };

        var rankedHands = hands.Select(hand => new { Hand = hand, Rank = rankHand(hand) }).ToList();
        int maxRank = rankedHands.Max(h => h.Rank);
        return rankedHands.Where(h => h.Rank == maxRank).Select(h => h.Hand);
    }
}