public static class ResistorColorTrio
{
    public static string Label(string[] colors)
    {
        Dictionary<string, int> colorValues = new Dictionary<string, int>()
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

        int mainValue = (colorValues[colors[0]] * 10) + colorValues[colors[1]];
        int zeros = colorValues[colors[2]];

        int resistance = mainValue * (int)Math.Pow(10, zeros);

        if (resistance >= 1000)
        {
            return $"{resistance / 1000} kiloohms";
        }
        else
        {
            return $"{resistance} ohms";
        }
    }
}