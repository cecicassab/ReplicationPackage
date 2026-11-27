public static class ResistorColorTrio
{
    public static string Label(string[] colors)
    {
        var colorCode = new Dictionary<string, int>
        {
            { "black", 0 },
            { "brown", 1 },
            { "red", 2 },
            { "orange", 3 },
            { "yellow", 4 },
            { "green", 5 },
            { "blue", 6 },
            { "violet", 7 },
            { "grey", 8 },
            { "white", 9 }
        };

        var first = colorCode[colors[0]];
        var second = colorCode[colors[1]];
        var third = colorCode[colors[2]];

        var value = first * 10 + second;
        var zeros = third;

        var result = value.ToString();
        if (zeros > 0)
        {
            result += "0".Multiply(zeros);
        }

        var output = result + " ohms";
        if (value >= 1000)
        {
            output = result switch
            {
                >= 1000000 => $"{value / 1000.0} megohms",
                >= 1000 => $"{value / 1000.0} kiloohms",
                _ => output
            };
        }

        return output;
    }
}

public static class StringExtensions
{
    public static string Multiply(this string s, int n)
    {
        var sb = new StringBuilder(s.Length * n);
        for (var i = 0; i < n; i++)
        {
            sb.Append(s);
        }
        return sb.ToString();
    }
}