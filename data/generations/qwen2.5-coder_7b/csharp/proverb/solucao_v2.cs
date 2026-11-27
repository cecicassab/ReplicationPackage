public static class Proverb
{
    public static string[] Recite(string[] subjects)
    {
        if (subjects == null || subjects.Length == 0)
        {
            return new string[0];
        }

        string[] proverb = new string[subjects.Length + 1];

        for (int i = 0; i < subjects.Length; i++)
        {
            proverb[i] = $"For want of a {subjects[i]} the {subjects[i + 1]} was lost.";
        }

        proverb[subjects.Length] = "And all for the want of a " + subjects[0] + ".";

        return proverb;
    }
}