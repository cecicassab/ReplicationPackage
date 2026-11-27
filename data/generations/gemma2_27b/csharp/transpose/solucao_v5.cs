public static class Transpose
{
    public static string String(string input)
    {
        var lines = input.Split('\n');
        var maxLength = lines.Max(line => line.Length);
        var transposed = new List<string>();

        for (int i = 0; i < maxLength; i++)
        {
            var transposedLine = "";
            foreach (var line in lines)
            {
                if (i < line.Length)
                {
                    transposedLine += line[i];
                }
                else
                {
                    transposedLine += " ";
                }
            }
            transposed.Add(transposedLine);
        }

        return string.Join("\n", transposed);
    }
}