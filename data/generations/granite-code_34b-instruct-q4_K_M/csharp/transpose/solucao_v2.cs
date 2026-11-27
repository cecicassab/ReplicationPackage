using System;
using System.Linq;

public static class Transpose
{
    public static string String(string input)
    {
        var rows = input.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        var columns = rows.Select(r => r.ToCharArray()).ToArray();
        var width = columns.Max(c => c.Length);

        for (int i = 0; i < columns.Length; i++)
        {
            var row = columns[i];
            if (row.Length < width)
            {
                Array.Resize(ref row, width);
            }
            columns[i] = row;
        }

        return string.Join("\n", columns.Select(c => new string(c)));
    }
}