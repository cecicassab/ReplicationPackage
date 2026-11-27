public static class Proverb
{
    public static string[] Recite(string[] subjects)
    {
        var proverb = new List<string>();

        for (int i = 0; i < subjects.Length - 1; i++)
        {
            var line = $"For want of a {subjects[i]} the {subjects[i + 1]} was lost.";
            proverb.Add(line);
        }

        var lastLine = "And all for the want of a " + subjects[0] + ".";
        proverb.Add(lastLine);

        return proverb.ToArray();
    }
}