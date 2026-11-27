using System;
using System.Collections.Generic;
using System.Linq;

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
                        .Select(card => new { Value = GetCardValue(card[0]), Suit = card[1] })
                        .OrderByDescending(card => card.Value)
                        .ToList();

        bool isStraight = IsStraight(cards);
        bool isFlush = IsFlush(cards);
        var valueCounts = cards.GroupBy(card => card.Value)
                               .ToDictionary(group => group.Key, group => group.Count());

        if (isStraight && isFlush && cards.First().Value == 14) return 10; // Royal Flush
        if (isStraight && isFlush) return 9; // Straight Flush
        if (valueCounts.Any(count => count.Value == 4)) return 8; // Four of a Kind
        if (valueCounts.Any(count => count.Value == 3) && valueCounts.Any(count => count.Value == 2)) return 7; // Full House
        if (isFlush) return 6; // Flush
        if (isStraight) return 5; // Straight
        if (valueCounts.Any(count => count.Value == 3)) return 4; // Three of a Kind
        if (valueCounts.Count(count => count.Value == 2) == 2) return 3; // Two Pair
        if (valueCounts.Any(count => count.Value == 2)) return 2; // One Pair
        return 1; // High Card
    }

    private static int GetCardValue(char cardValue)
    {
        switch (cardValue)
        {
            case 'T': return 10;
            case 'J': return 11;
            case 'Q': return 12;
            case 'K': return 13;
            case 'A': return 14;
            default: return cardValue - '0';
        }
    }

    private static bool IsStraight(List<dynamic> cards)
    {
        for (int i = 0; i < cards.Count - 1; i++)
        {
            if (cards[i].Value - cards[i + 1].Value != 1)
            {
                if (i == 0 && cards[0].Value == 14 && cards.Last().Value == 2)
                {
                    return cards.Skip(1).All((card, index) => card.Value == 5 + index);
                }
                return false;
            }
        }
        return true;
    }

    private static bool IsFlush(List<dynamic> cards)
    {
        return cards.DistinctBy(card => card.Suit).Count() == 1;
    }
}