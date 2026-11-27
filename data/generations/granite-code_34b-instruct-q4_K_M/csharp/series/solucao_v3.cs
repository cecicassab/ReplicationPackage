public static class Series
{
    public static string[] Slices(string numbers, int sliceLength)
    {
        if (sliceLength > numbers.Length)
        {
            throw new ArgumentException("slice length cannot be greater than the string length");
        }

        var slices = new List<string>();

        for (int i = 0; i <= numbers.Length - sliceLength; i++)
        {
            slices.Add(numbers.Substring(i, sliceLength));
        }

        return slices.ToArray();
    }
}