using System;
using System.Text;

public static class Diamond
{
    public static string Make(char target)
    {
        int size = target - 'A' + 1;
        StringBuilder diamond = new StringBuilder();

        for (int i = 0; i < size; i++)
        {
            int spaces = size - i - 1;
            int letters = 2 * i + 1;
            diamond.AppendLine(new string(' ', spaces) + new string((char)('A' + i), letters) + new string(' ', spaces));
        }

        for (int i = size - 2; i >= 0; i--)
        {
            int spaces = size - i - 1;
            int letters = 2 * i + 1;
            diamond.AppendLine(new string(' ', spaces) + new string((char)('A' + i), letters) + new string(' ', spaces));
        }

        return diamond.ToString();
    }
}