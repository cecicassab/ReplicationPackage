public static class Diamond
{
    public static string Make(char target)
    {
        int targetPosition = target - 'A' + 1;
        int size = 2 * targetPosition - 1;
        char[][] diamond = new char[size][];

        int center = (size - 1) / 2;

        for (int i = 0; i < size; i++)
        {
            int level = Math.Min(i, size - i - 1);
            char currentLetter = (char)('A' + level);

            char[] row = new char[size];
            for (int j = 0; j < size; j++)
            {
                row[j] = ' ';
            }

            int left = center - level;
            int right = center + level;

            if (left == right)
            {
                row[left] = currentLetter;
            }
            else
            {
                row[left] = currentLetter;
                row[right] = currentLetter;
            }

            diamond[i] = row;
        }

        return string.Join("\n", diamond.Select(r => new string(r)));
    }
}