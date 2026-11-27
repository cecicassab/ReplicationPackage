public static class Transpose
{
    public static string String(string input)
    {
        var lines = input.Split(new[] { '\n' }, StringSplitOptions.None);
        var maxLength = lines.Max(l => l.Length);
        var transposed = new List<string>();

        for (int i = 0; i < maxLength; i++)
        {
            var row = new StringBuilder();
            foreach (var line in lines)
            {
                if (i < line.Length)
                {
                    row.Append(line[i]);
                }
                else
                {
                    row.Append(' ');
                }
            }
            transposed.Add(row.ToString());
        }

        return string.Join("\n", transposed);
    }
}