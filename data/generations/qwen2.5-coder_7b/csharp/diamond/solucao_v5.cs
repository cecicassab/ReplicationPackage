using System;
using System.Text;

public static class Diamond
{
    public static string Make(char target)
    {
        int size = (target - 'A') * 2 + 1;
        StringBuilder diamond = new StringBuilder();

        for (int i = 0; i < size; i++)
        {
            int spaces = Math.Abs(i - (size / 2));
            int letters = size - 2 * spaces;

            for (int j = 0; j < spaces; j++)
            {
                diamond.Append(' ');
            }

            for (int j = 0; j < letters / 2; j++)
            {
                diamond.Append((char)('A' + spaces + j));
                diamond.Append((char)('A' + spaces + j));
            }

            if (letters > 0)
            {
                diamond.Append((char)('A' + spaces + letters / 2));
            }

            for (int j = spaces; j > 0; j--)
            {
                diamond.Append(' ');
            }

            diamond.AppendLine();
        }

        return diamond.ToString();
    }
}