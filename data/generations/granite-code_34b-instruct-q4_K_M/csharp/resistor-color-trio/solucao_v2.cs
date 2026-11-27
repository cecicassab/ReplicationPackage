using System;
using System.Collections.Generic;
using System.Linq;

public static class ResistorColorTrio
{
    public static string Label(string[] colors)
    {
        var colorCode = new Dictionary<string, int>
        {
            { "black", 0 },
            { "brown", 1 },
            { "red", 2 },
            { "orange", 3 },
            { "yellow", 4 },
            { "green", 5 },
            { "blue", 6 },
            { "violet", 7 },
            { "grey", 8 },
            { "white", 9 }
        };

        var value = colors.Take(2).Aggregate(1, (current, color) => current * 10 + colorCode[color]);
        var zeros = colorCode[colors.Last()];
        var ohms = Math.Pow(10, zeros);

        var valueWithPrefix = value switch
        {
            >= 1000 => $"{value / ohms} kiloohms",
            _ => $"{value} ohms"
        };

        return valueWithPrefix;
    }
}