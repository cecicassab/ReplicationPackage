using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class Diamond
{
    public static string Make(char target)
    {
        if (target < 'A' || target > 'Z')
        {
            throw new ArgumentException("Input must be a letter from 'A' to 'Z'.");
        }

        int n = target - 'A';
        int width = 2 * n + 1;
        var diamond = new StringBuilder();

        for (int i = 0; i <= n; i++)
        {
            char letter = (char)('A' + i);
            int spaces = n - i;
            string row = new string(' ', spaces) + letter + new string(' ', 2 * i) + (i > 0 ? letter : "") + new string(' ', spaces);
            diamond.AppendLine(row);
        }

        for (int i = n - 1; i >= 0; i--)
        {
            char letter = (char)('A' + i);
            int spaces = n - i;
            string row = new string(' ', spaces) + letter + new string(' ', 2 * i) + (i > 0 ? letter : "") + new string(' ', spaces);
            diamond.AppendLine(row);
        }

        return diamond.ToString();
    }
}