public static class Proverb
{
    public static string[] Recite(string[] subjects)
    {
        var proverb = new List<string>();
        for (var i = 0; i < subjects.Length - 1; i++)
        {
            var start = $"For want of a {subjects[i]} ";
            var end = $"{subjects[i + 1]} was lost.";
            proverb.Add(start + end);
        }
        proverb.Add($"And all for the want of a {subjects[0]}.");
        return proverb.ToArray();
    }
}