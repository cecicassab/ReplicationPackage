public static class ResistorColorTrio
{
    public static string Label(string[] colors)
    {
        var colorCode = colors.Select(c => c switch
        {
            "black" => "0",
            "brown" => "1",
            "red" => "2",
            "orange" => "3",
            "yellow" => "4",
            "green" => "5",
            "blue" => "6",
            "violet" => "7",
            "grey" => "8",
            "white" => "9",
            _ => throw new ArgumentException("Invalid color: " + c)
        }).Aggregate((a, b) => a + b);

        var value = int.Parse(colorCode.Substring(0, 2));
        var zeros = int.Parse(colorCode.Substring(2));
        var ohms = value * (int)Math.Pow(10, zeros);

        var prefix = "";
        if (ohms >= 1000)
        {
            prefix = "kilo";
            ohms /= 1000;
        }

        return $"{ohms} {prefix}ohms";
    }
}