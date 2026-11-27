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

        int firstDigit = colorValues[colors[0]];
        int secondDigit = colorValues[colors[1]];
        int zeroCount = colorValues[colors[2]];

        long resistanceValue = (firstDigit * 10 + secondDigit) * (long)Math.Pow(10, zeroCount);

        if (resistanceValue >= 1000)
        {
            resistanceValue /= 1000;
            return $"{resistanceValue} kiloohms";
        }
        else
        {
            return $"{resistanceValue} ohms";
        }
    }
}