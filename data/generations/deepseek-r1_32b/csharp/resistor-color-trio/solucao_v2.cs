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

        int d1 = colorMap[colors[0]];
        int d2 = colorMap[colors[1]];
        int d3 = colorMap[colors[2]];

        long main = d1 * 10 + d2;
        long multiplier = (long)Math.Pow(10, d3);
        long totalOhms = main * multiplier;

        long[] units = { 1000000000, 1000000, 1000 };
        string[] unitNames = { "gigaohms", "megaohms", "kiloohms" };

        for (int i = 0; i < units.Length; i++)
        {
            if (totalOhms % units[i] == 0)
            {
                long value = totalOhms / units[i];
                return $"{value} {unitNames[i]}";
            }
        }

        return $"{totalOhms} ohms";
    }
}