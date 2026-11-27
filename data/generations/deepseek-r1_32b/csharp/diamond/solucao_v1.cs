using System.Collections.Generic;

public static class Diamond
{
    public static string Make(char target)
    {
        int n = target - 'A' + 1;
        int size = 2 * n - 1;
        int middleRow = (size - 1) / 2;
        List<string> rows = new List<string>();

        for (int i = 0; i < size; i++)
        {
            int leadingSpaces = Math.Abs(i - middleRow);
            int level = Math.Min(i, size - 1 - i);
            char currentLetter = (char)('A' + level);

            string letters;
            if (i == 0 || i == size - 1)
            {
                letters = currentLetter.ToString();
            }
            else
            {
                int spacesBetween = size - 2 * leadingSpaces - 2;
                letters = currentLetter.ToString() + new string(' ', spacesBetween) + currentLetter.ToString();
            }

            string row = new string(' ', leadingSpaces) + letters + new string(' ', leadingSpaces);
            rows.Add(row);
        }

        return string.Join("\n", rows);
    }
}