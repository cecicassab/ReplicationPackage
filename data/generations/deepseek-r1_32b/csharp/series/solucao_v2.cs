using System.Collections.Generic;

public static class Series
{
    public static string[] Slices(string numbers, int sliceLength)
    {
        if (numbers == null || sliceLength <= 0 || sliceLength > numbers.Length)
        {
            return new string[0];
        }

        List<string> result = new List<string>();
        int maxIndex = numbers.Length - sliceLength;

        for (int i = 0; i <= maxIndex; i++)
        {
            result.Add(numbers.Substring(i, sliceLength));
        }

        return result.ToArray();
    }
}