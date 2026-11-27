public static class Series
{
    public static string[] Slices(string numbers, int sliceLength)
    {
        if (numbers == null || sliceLength <= 0 || sliceLength > numbers.Length)
        {
            return new string[0];
        }

        int numberOfSlices = numbers.Length - sliceLength + 1;
        string[] result = new string[numberOfSlices];

        for (int i = 0; i < numberOfSlices; i++)
        {
            result[i] = numbers.Substring(i, sliceLength);
        }

        return result;
    }
}