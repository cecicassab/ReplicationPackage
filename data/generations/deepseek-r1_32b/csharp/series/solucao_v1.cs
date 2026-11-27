public static class Series
{
    public static string[] Slices(string numbers, int sliceLength)
    {
        if (numbers == null)
        {
            return new string[0];
        }
        int len = numbers.Length;
        if (sliceLength <= 0 || sliceLength > len)
        {
            return new string[0];
        }
        int numberOfSlices = len - sliceLength + 1;
        List<string> slices = new List<string>();
        for (int i = 0; i < numberOfSlices; i++)
        {
            slices.Add(numbers.Substring(i, sliceLength));
        }
        return slices.ToArray();
    }
}