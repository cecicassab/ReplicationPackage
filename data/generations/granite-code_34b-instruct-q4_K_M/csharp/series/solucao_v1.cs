using System;
using System.Collections.Generic;

public static class Series
{
    public static string[] Slices(string numbers, int sliceLength)
    {
        if (sliceLength <= 0)
        {
            throw new ArgumentException("sliceLength must be greater than 0");
        }
        if (sliceLength > numbers.Length)
        {
            throw new ArgumentException("sliceLength must be less than or equal to the length of the input string");
        }
        var result = new List<string>();
        for (int i = 0; i <= numbers.Length - sliceLength; i++)
        {
            result.Add(numbers.Substring(i, sliceLength));
        }
        return result.ToArray();
    }
}