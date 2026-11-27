public static class Transpose
{
    public static string String(string input)
    {
        var rows = input.Split('\n');
        var columns = rows.Max(r => r.Length);
        var result = new StringBuilder();

        for (var column = 0; column < columns; column++)
        {
            for (var row = 0; row < rows.Length; row++)
            {
                var currentRow = rows[row];
                if (currentRow.Length > column)
                {
                    result.Append(currentRow[column]);
                }
            }
            result.Append('\n');
        }

        return result.ToString();
    }
}