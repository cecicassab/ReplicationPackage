using System;
using System.Linq;

public static class Diamond
{
    public static string Make(char target)
    {
        var size = target - 'A' + 1;
        var diamond = string.Join("\n", Enumerable.Range('A', size).Select(MakeRow));
        return diamond.Replace(target.ToString(), target.ToString().ToUpper());
    }

    private static string MakeRow(char c)
    {
        var row = c.ToString();
        var size = c - 'A' + 1;
        var leadingSpaces = size - (row.Length - 1);
        var trailingSpaces = size - leadingSpaces - 1;
        return new string(' ', leadingSpaces) + row + new string(' ', trailingSpaces);
    }
}