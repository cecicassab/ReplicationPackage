using System;
using System.Collections.Generic;
using System.Linq;

public static class Transpose
{
    public static string String(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        var lines = input.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        int maxLength = lines.Max(line => line.Length);

        var transposed = new List<string>();
        for (int i = 0; i < maxLength; i++)
        {
            var column = new List<char>();
            foreach (var line in lines)
            {
                if (i < line.Length)
                {
                    column.Add(line[i]);
                }
                else
                {
                    column.Add(' ');
                }
            }
            transposed.Add(new string(column.ToArray()));
        }

        return string.Join("\n", transposed);
    }
}