public static class Transpose
{
    public static string String(string input)
    {
        var rows = input.Split('\n');
        var width = rows.Max(r => r.Length);
        var result = new string[width];

        for (var i = 0; i < width; i++)
        {
            result[i] = string.Join("", rows.Select(r => i < r.Length ? r[i].ToString() : " ").ToArray());
        }

        return string.Join("\n", result);
    }
}