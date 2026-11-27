public static class Diamond
{
    public static string Make(char target)
    {
        int size = target - 'A' + 1;
        int maxRow = size - 1;
        int padding = size / 2;

        var lines = new List<string>();

        for (int i = 0; i < size; i++)
        {
            int currentRow = Math.Abs(i - maxRow);
            int spaces = padding - currentRow;
            int letters = 2 * currentRow + 1;
            string line = new string(' ', spaces) + new string((char)('A' + currentRow), letters) + new string(' ', spaces);
            lines.Add(line);
        }

        for (int i = size - 2; i >= 0; i--)
        {
            lines.Add(lines[i]);
        }

        return string.Join(Environment.NewLine, lines);
    }
}