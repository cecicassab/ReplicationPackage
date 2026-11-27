public static class Diamond
{
    public static string Make(char target)
    {
        var diamond = new StringBuilder();
        var alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ";
        var index = alphabet.IndexOf(target);
        var size = index * 2 + 1;
        var first = 'A';
        var last = 'Z';

        for (var row = 0; row < size; row++)
        {
            var start = new string(' ', size - row - 1);
            var end = new string(' ', row);
            var letters = new string(' ', Math.Abs(index - row) * 2);
            var letter = (char)(first + index - row);

            if (row < index)
            {
                letters = $"{letter}{letters}{letter}";
            }
            else if (row > index)
            {
                letters = $"{letter}{letters}{letter}";
            }
            else
            {
                letters = $"{letter}";
            }

            diamond.Append($"{start}{letters}{end}{Environment.NewLine}");
        }

        return diamond.ToString();
    }
}