using System;
using System.Collections.Generic;

public static class ResistorColorTrio
{
    public static string Label(string[] colors)
    {
        Dictionary<string, int> colorValues = new Dictionary<string, int>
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

        int firstDigit = colorValues[colors[0]];
        int secondDigit = colorValues[colors[1]];
        int multiplier = colorValues[colors[2]];

        int resistanceValue = (firstDigit * 10 + secondDigit) * (int)Math.Pow(10, multiplier);

        string unit = "ohms";
        if (resistanceValue >= 1000)
        {
            resistanceValue /= 1000;
            unit = "kiloohms";
        }

        return $"{resistanceValue} {unit}";
    }
}