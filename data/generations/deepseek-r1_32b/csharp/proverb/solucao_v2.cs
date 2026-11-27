public static class Proverb
{
    public static string[] Recite(string[] subjects)
    {
        if (subjects == null || subjects.Length == 0)
        {
            return new string[0];
        }

        int n = subjects.Length;
        string[] result = new string[n];

        for (int i = 0; i < n - 1; i++)
        {
            string current = subjects[i];
            string next = subjects[i + 1];
            result[i] = $"For want of a {current} the {next} was lost.";
        }

        result[n - 1] = $"And all for the want of a {subjects[0]}.";

        return result;
    }
}