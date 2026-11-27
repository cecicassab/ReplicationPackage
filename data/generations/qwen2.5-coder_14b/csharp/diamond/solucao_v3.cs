using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class Diamond
{
    public static string Make(char target)
    {
        if (target < 'A' || target > 'Z')
            throw new ArgumentException("Input must be a letter from 'A' to 'Z'.");

        int size = target - 'A' + 1;
        var diamond = new StringBuilder();

        for (int i = 0; i < size; i++)
        {
            char letter = (char)('A' + i);
            int spaces = size - i - 1;
            string row = new string(' ', spaces) + letter;

            if (i > 0)
            {
                row += new string(' ', 2 * i - 1) + letter;
            }

            row += Environment.NewLine;
            diamond.Append(row);
        }

        for (int i = size - 2; i >= 0; i--)
        {
            diamond.Append(diamond.ToString().Split('\n')[i]);
        }

        return diamond.ToString();
    }
}