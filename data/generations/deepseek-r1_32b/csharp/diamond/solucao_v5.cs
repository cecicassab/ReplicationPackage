using System.Text;

public static class Diamond
{
    public static string Make(char target)
    {
        int size = 2 * (target - 'A') + 1;
        StringBuilder result = new StringBuilder();

        for (int row = 0; row < size; row++)
        {
            int level = Math.Min(row, size - 1 - row);
            char currentLetter = (char)('A' + level);
            int leadingSpaces = (size - 1 - 2 * level) / 2;

            string lettersPart;
            if (level == 0)
            {
                lettersPart = currentLetter.ToString();
            }
            else
            {
                int spacesBetween = 2 * level - 1;
                lettersPart = currentLetter.ToString() + new string(' ', spacesBetween) + currentLetter.ToString();
            }

            string rowString = new string(' ', leadingSpaces) + lettersPart + new string(' ', leadingSpaces);
            result.AppendLine(rowString);
        }

        return result.ToString().TrimEnd('\n');
    }
}