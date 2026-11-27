public static class Poker
{
    public static IEnumerable<string> BestHands(IEnumerable<string> hands)
    {
        var groups = hands.GroupBy(x => x.Replace(" ", ""))
            .Select(x => new { Key = x.Key, Count = x.Count() })
            .OrderByDescending(x => x.Count)
            .ThenByDescending(x => x.Key);

        var bestHands = new List<string>();
        var bestCount = 0;
        foreach (var group in groups)
        {
            if (group.Count > bestCount)
            {
                bestHands.Clear();
                bestHands.Add(group.Key);
                bestCount = group.Count;
            }
            else if (group.Count == bestCount)
            {
                bestHands.Add(group.Key);
            }
        }

        return bestHands.Select(x => x.Replace("S", " of Spades")
            .Replace("D", " of Diamonds")
            .Replace("H", " of Hearts")
            .Replace("C", " of Clubs"));
    }
}