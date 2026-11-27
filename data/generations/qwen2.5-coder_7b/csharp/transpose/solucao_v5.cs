using System.Security.Cryptography;
using System.Text;
using System.Diagnostics;
using System.Numerics;
using System;
using System.Collections.Generic;
using System.Linq;

public static class Transpose
{
    public static string String(string input)
    {
        var lines = input.Split(new[] { '\n' }, StringSplitOptions.None);
        int maxLength = lines.Max(line => line.Length);

        var transposed = new List<string>();

        for (int i = 0; i < maxLength; i++)
        {
            var newRow = new char[lines.Length];
            for (int j = 0; j < lines.Length; j++)
            {
                if (i < lines[j].Length)
                {
                    newRow[j] = lines[j][i];
                }
                else
                {
                    newRow[j] = ' ';
                }
            }
            transposed.Add(new string(newRow));
        }

        return string.Join("\n", transposed);
    }
}