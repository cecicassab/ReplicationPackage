public static class Transpose
{
    public static string String(string input)
    {
        var rows = input.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries);
        var width = rows.Max(row => row.Length);
        var transposed = new string[width];

        foreach (var row in rows)
        {
            for (var i = 0; i < row.Length; i++)
            {
                transposed[i] += row[i];
            }

            for (var i = row.Length; i < width; i++)
            {
                transposed[i] += " ";
            }
        }

        return string.Join("\n", transposed);
    }
}