public static class Transpose
{
    public static string String(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return string.Empty;
        }

        string[] lines = input.Split('\n');
        int maxLength = lines.Max(line => line.Length);

        char[][] transposed = new char[maxLength][];

        for (int i = 0; i < maxLength; i++)
        {
            transposed[i] = new char[lines.Length];
            for (int j = 0; j < lines.Length; j++)
            {
                transposed[i][j] = i < lines[j].Length ? lines[j][i] : ' ';
            }
        }

        return string.Join("\n", transposed.Select(line => new string(line).TrimEnd()));
    }
}