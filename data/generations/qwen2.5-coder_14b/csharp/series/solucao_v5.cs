public static class Series
{
    public static string[] Slices(string numbers, int sliceLength)
    {
        if (sliceLength > numbers.Length || sliceLength <= 0)
        {
            return new string[0];
        }

        List<string> slices = new List<string>();

        for (int i = 0; i <= numbers.Length - sliceLength; i++)
        {
            slices.Add(numbers.Substring(i, sliceLength));
        }

        return slices.ToArray();
    }
}