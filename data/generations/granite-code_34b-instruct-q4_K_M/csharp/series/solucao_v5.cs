public static class Series
{
    public static string[] Slices(string numbers, int sliceLength)
    {
        if (sliceLength > numbers.Length)
        {
            throw new ArgumentException("sliceLength cannot be greater than the length of the input string");
        }

        var result = new List<string>();

        for (int i = 0; i <= numbers.Length - sliceLength; i++)
        {
            result.Add(numbers.Substring(i, sliceLength));
        }

        return result.ToArray();
    }
}