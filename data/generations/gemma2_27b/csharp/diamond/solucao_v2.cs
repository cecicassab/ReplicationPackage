public static class Diamond
{
    public static string Make(char target)
    {
        if (target < 'A' || target > 'Z')
        {
            throw new ArgumentException("Input must be a letter between A and Z.");
        }

        int size = (target - 'A') * 2 + 1;
        string[] diamond = new string[size];

        for (int i = 0; i < size; i++)
        {
            int letterDistance = Math.Abs(i - (size - 1) / 2);
            char letter = (char)('A' + letterDistance);

            diamond[i] = string.Format("{0}{1}{0}", new string(' ', letterDistance), new string(letter, 1 + (size - 1) / 2 - letterDistance));
        }

        return string.Join("\n", diamond);
    }
}