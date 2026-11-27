public static class ResistorColorTrio
{
    public static string Label(string[] colors)
    {
        int[] colorValues = new int[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };
        int mainValue = colorValues[colorValues.IndexOf(colors[0])] * 10 + colorValues[colorValues.IndexOf(colors[1])];
        int zeroCount = colorValues[colorValues.IndexOf(colors[2])];
        string result = mainValue * (int)Math.Pow(10, zeroCount) + " ohms";
        if (zeroCount >= 3)
        {
            result = (mainValue * (int)Math.Pow(10, zeroCount) / 1000) + " kiloohms";
        }
        return result;
    }
}