public static class Diamond
{
    public static string Make(char target)
    {
        if (!char.IsLetter(target) || !char.IsUpper(target))
        {
            throw new ArgumentException("Input must be an uppercase letter.");
        }

        int size = target - 'A' + 1;
        string[] diamond = new string[size * 2 - 1];

        for (int i = 0; i < size; i++)
        {
            char letter = (char)('A' + i);
            diamond[i] = string.Format("{0}{1}{0}", new string(' ', size - i - 1), new string(letter, 2 * i + 1));
            diamond[size * 2 - i - 2] = diamond[i];
        }

        return string.Join("\n", diamond);
    }
}