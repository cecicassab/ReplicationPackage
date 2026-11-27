using System;
using System.Linq;

public static class Diamond
{
    public static string Make(char target)
    {
        var size = target - 'A' + 1;
        var diamond = string.Join("\n",
            Enumerable.Range('A', size)
                .Select(c => MakeLine(c, size)));

        return diamond;
    }

    private static string MakeLine(char c, int size)
    {
        var line = new string(c, 2 * (size - (c - 'A')) + 1);
        var spaces = new string(' ', size - (c - 'A') - 1);

        return $"{spaces}{line}{spaces}";
    }
}