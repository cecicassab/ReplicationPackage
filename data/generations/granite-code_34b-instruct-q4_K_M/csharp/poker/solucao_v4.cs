public static class Poker
{
    public static IEnumerable<string> BestHands(IEnumerable<string> hands)
    {
        var groups = hands
            .Select(hand => new
            {
                Hand = hand,
                Values = hand.Replace(" ", "").Replace("A", "14").Replace("J", "11").Replace("Q", "12").Replace("K", "13").Split(',').Select(int.Parse).ToArray()
            })
            .GroupBy(x => x.Values.Sum())
            .OrderByDescending(g => g.Key)
            .ThenByDescending(g =>
            {
                var first = g.First();
                var values = first.Values;
                if (values.Length == 5)
                {
                    if (values[0] == values[1] && values[1] == values[2] && values[2] == values[3]) return 4;
                    if (values[1] == values[2] && values[2] == values[3] && values[3] == values[4]) return 4;
                    if (values[0] == values[1] && values[1] == values[2] && values[2] != values[3]) return 3;
                    if (values[1] == values[2] && values[2] == values[3] && values[3] != values[4]) return 3;
                    if (values[0] == values[1] && values[1] != values[2] && values[2] == values[3]) return 2;
                    if (values[1] == values[2] && values[2] != values[3] && values[3] == values[4]) return 2;
                    if (values[0] == values[1] && values[1] != values[2] && values[2] != values[3]) return 1;
                    if (values[1] == values[2] && values[2] != values[3] && values[3] != values[4]) return 1;
                    return 0;
                }
                if (values.Length == 4)
                {
                    if (values[0] == values[1] && values[1] == values[2]) return 3;
                    if (values[1] == values[2] && values[2] == values[3]) return 3;
                    if (values[0] == values[1] && values[1] != values[2]) return 2;
                    if (values[1] == values[2] && values[2] != values[3]) return 2;
                    if (values[0] == values[1] || values[1] == values[2]) return 1;
                    return 0;
                }
                if (values.Length == 3)
                {
                    if (values[0] == values[1]) return 2;
                    if (values[1] == values[2]) return 2;
                    return 1;
                }
                if (values.Length == 2)
                {
                    if (values[0] == values[1]) return 1;
                    return 0;
                }
                return 0;
            });
        var best = groups.First();
        return best.Select(x => x.Hand);
    }
}