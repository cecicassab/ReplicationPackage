public static class ResistorColorTrio
{
    public static string Label(string[] colors)
    {
        int[] colorValues = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        int multiplier = colorValues[Array.IndexOf(colorValues, colorValues[2])];

        int mainValue = int.Parse(colorValues[Array.IndexOf(colorValues, colorValues[0]).ToString()] + 
                                  colorValues[Array.IndexOf(colorValues, colorValues[1]).ToString()]);

        string result = mainValue * (int)Math.Pow(10, multiplier) + " ohms";

        if (multiplier >= 3)
        {
            result = (mainValue * (int)Math.Pow(10, multiplier) / 1000) + " kiloohms";
        }

        return result;
    }
}