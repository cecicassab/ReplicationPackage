using System;
using System.Linq;

public static class Diamond
{
    public static string Make(char target)
    {
        var size = target - 'A' + 1;
        var top = Enumerable.Range('A', size)
            .Select(c => MakeLine(c, size));
        var bottom = Enumerable.Range('A', size - 2)
            .Reverse()
            .Select(c => MakeLine(c, size));
        var middle = Enumerable.Range(0, size - 1)
            .Select(i => MakeMiddle(i, size));
        return string.Join("\n", top.Concat(middle).Concat(bottom));
    }

    private static string MakeLine(char c, int size)
    {
        var line = new string(c, 2 * (size - (c - 'A')) + 1);
        var spaces = new string(' ', size - (c - 'A') - 1);
        return $"{spaces}{line}{spaces}";
    }

    private static string MakeMiddle(int i, int size)
    {
        var c = 'A' + size - 2 - i;
        var spaces = new string(' ', size - 1 - i);
        return $"{spaces}{c}{spaces}";
    }
}