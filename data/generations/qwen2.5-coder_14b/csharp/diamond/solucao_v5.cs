using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

public static class Diamond
{
    public static string Make(char target)
    {
        if (target < 'A' || target > 'Z')
            throw new ArgumentException("Input must be an uppercase letter from 'A' to 'Z'.");

        int n = target - 'A';
        int size = 2 * n + 1;
        var diamond = new StringBuilder();

        for (int i = 0; i < size; i++)
        {
            char letter = (char)('A' + Math.Abs(n - i));
            int spaces = Math.Abs(n - i);
            string row = new string(' ', spaces) + letter + new string(' ', 2 * n - 2 * spaces) + letter + new string(' ', spaces);
            diamond.AppendLine(row);
        }

        return diamond.ToString();
    }
}