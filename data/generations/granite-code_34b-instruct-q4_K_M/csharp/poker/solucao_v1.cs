public static class Poker
{
    public static IEnumerable<string> BestHands(IEnumerable<string> hands)
    {
        var groups = hands
            .Select(hand => new { Hand = hand, Values = hand.Replace(" ", "").Replace("A", "14").Replace("J", "11").Replace("Q", "12").Replace("K", "13").Split(',').Select(int.Parse).ToArray() })
            .GroupBy(x => x.Values.Sum())
            .OrderByDescending(x => x.Key)
            .Select(g => g.OrderByDescending(x => x.Values.Max()).ThenBy(x => x.Values.Min()).Select(x => x.Hand).ToArray())
            .ToArray();

        return groups.First();
    }
}