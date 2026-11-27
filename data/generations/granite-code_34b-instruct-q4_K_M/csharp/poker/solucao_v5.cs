public static class Poker
{
    public static IEnumerable<string> BestHands(IEnumerable<string> hands)
    {
        var groups = hands
            .Select(hand => new
            {
                Hand = hand,
                Values = hand.Replace(" ", "")
                    .Split(',')
                    .Select(value => value[0])
                    .Select(v => v == 'T' ? 10 : v == 'J' ? 11 : v == 'Q' ? 12 : v == 'K' ? 13 : v == 'A' ? 14 : int.Parse(v.ToString()))
            })
            .GroupBy(h => h.Values)
            .OrderByDescending(g => g.Count())
            .ThenByDescending(g =>
            {
                var first = g.First();
                if (first.Values.Count(v => v == 14) == 4) return 5;
                if (first.Values.Count(v => v == 13) == 3) return 4;
                if (first.Values.Count(v => v == 12) == 3) return 3;
                if (first.Values.Count(v => v == 11) == 3) return 2;
                if (first.Values.Count(v => v == 10) == 3) return 1;
                return 0;
            });

        var bestHands = groups.First().Select(h => h.Hand);
        return bestHands;
    }
}