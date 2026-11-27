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

        if (value >= 100)
        {
            var prefix = "kilo";
            value /= 1000;
            zeros -= 2;
            return $"{value} {prefix}ohms";
        }

        return $"{value}{new string('0', zeros)} ohms";
    }
}