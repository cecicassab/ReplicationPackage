public static class Transpose
{
    public static string String(string input)
    {
        var rows = input.Split('\n');
        var columns = rows.Select(r => r.ToCharArray()).ToArray();
        var width = columns.Max(c => c.Length);
        var height = columns.Length;
        var result = new string[width][];

        for (var x = 0; x < width; x++)
        {
            result[x] = new string(' ', height);
        }

        for (var y = 0; y < height; y++)
        {
            var row = columns[y];
            var length = row.Length;

            for (var x = 0; x < length; x++)
            {
                result[x][y] = row[x].ToString();
            }
        }

        return string.Join("\n", result);
    }
}