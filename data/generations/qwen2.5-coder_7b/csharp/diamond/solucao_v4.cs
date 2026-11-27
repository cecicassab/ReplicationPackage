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
            int letters = size - spaces * 2 - 1;
            diamond.AppendLine(new string(' ', spaces) + new string((char)('A' + i), letters) + new string(' ', spaces));
        }

        return diamond.ToString();
    }
}