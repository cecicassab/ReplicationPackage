using System;
using System.Collections.Generic;
using System.Linq;

public static class Transpose
{
    public static string String(string input)
    {
        if (string.IsNullOrEmpty(input)) return input;

        var lines = input.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        int maxLength = lines.Max(line => line.Length);

        var transposed = new List<string>();

        for (int i = 0; i < maxLength; i++)
        {
            var newRow = string.Join("", lines.Select(line => i < line.Length ? line[i] : ' '));
            transposed.Add(newRow);
        }

        return string.Join("\n", transposed);
    }
}