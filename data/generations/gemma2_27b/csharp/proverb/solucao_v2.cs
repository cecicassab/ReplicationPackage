public static class Proverb
{
    public static string[] Recite(string[] subjects)
    {
        string[] proverbLines = new string[subjects.Length];
        for (int i = 0; i < subjects.Length - 1; i++)
        {
            proverbLines[i] = $"For want of a {subjects[i]} the {subjects[i + 1]} was lost.";
        }
        proverbLines[subjects.Length - 1] = $"And all for the want of a {subjects[0]}.";
        return proverbLines;
    }
}