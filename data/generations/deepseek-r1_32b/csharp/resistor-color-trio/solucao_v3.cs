using System;
using System.Collections.Generic;

public static class ResistorColorTrio
{
    public static string Label(string[] colors)
    {
        var colorMap = new Dictionary<string, int>
        {
            {"black", 0},
            {"brown", 1},
            {"red", 2},
            {"orange", 3},
            {"yellow", 4},
            {"green", 5},
            {"blue", 6},
            {"violet", 7},
            {"grey", 8},
            {"white", 9}
        };

        int digit1 = colorMap[colors[0]];
        int digit2 = colorMap[colors[1]];
        int multiplier = colorMap[colors[2]];

        long mainValue = digit1 * 10 + digit2;
        long totalOhms = mainValue * (long)Math.Pow(10, multiplier);

        var prefixes = new List<Tuple<string, long>>
        {
            Tuple.Create("tera", 1000000000000),
            Tuple.Create("giga", 1000000000),
            Tuple.Create("mega", 1000000),
            Tuple.Create("kilo", 1000)
        };

        foreach (var prefix in prefixes)
        {
            if (totalOhms % prefix.Item2 == 0)
            {
                long value = totalOhms / prefix.Item2;
                return $"{value} {prefix.Item1}ohms";
            }
        }

        return $"{totalOhms} ohms";
    }
}