using System;
using System.Collections.Generic;

public static class ResistorColorTrio
{
    public static string Label(string[] colors)
    {
        var colorValues = new Dictionary<string, int>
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

        int digit1 = colorValues[colors[0]];
        int digit2 = colorValues[colors[1]];
        int exponent = colorValues[colors[2]];

        int mainValue = digit1 * 10 + digit2;
        long multiplier = (long)Math.Pow(10, exponent);
        long totalOhms = mainValue * multiplier;

        long giga = 1000000000;
        long mega = 1000000;
        long kilo = 1000;

        if (totalOhms >= giga)
        {
            double value = (double)totalOhms / giga;
            if (value == (long)value)
            {
                return $"{(long)value} gigaohms";
            }
            else
            {
                return $"{value} gigaohms";
            }
        }
        else if (totalOhms >= mega)
        {
            double value = (double)totalOhms / mega;
            if (value == (long)value)
            {
                return $"{(long)value} megaohms";
            }
            else
            {
                return $"{value} megaohms";
            }
        }
        else if (totalOhms >= kilo)
        {
            double value = (double)totalOhms / kilo;
            if (value == (long)value)
            {
                return $"{(long)value} kiloohms";
            }
            else
            {
                return $"{value} kiloohms";
            }
        }
        else
        {
            return $"{totalOhms} ohms";
        }
    }
}