public static class Say
{
    private static readonly string[] _numbers = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
    private static readonly string[] _tens = { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

    public static string InEnglish(long number)
    {
        if (number == 0)
            return _numbers[0];

        var words = new Stack<string>();

        if ((number / 1000000000) > 0)
        {
            words.Push(InEnglish(number / 1000000000));
            words.Push("billion");
            number %= 1000000000;
        }

        if ((number / 1000000) > 0)
        {
            words.Push(InEnglish(number / 1000000));
            words.Push("million");
            number %= 1000000;
        }

        if ((number / 1000) > 0)
        {
            words.Push(InEnglish(number / 1000));
            words.Push("thousand");
            number %= 1000;
        }

        if (number > 0)
        {
            if (words.Count > 0)
                words.Push("and");

            var str = InEnglish(number);
            words.Push(str);
        }

        return string.Join(" ", words.Reverse());
    }

    private static string InEnglish(int number)
    {
        if (number < 20)
            return _numbers[number];

        var words = new List<string>();
        words.Add(_tens[number / 10]);
        if ((number % 10) > 0)
            words.Add(_numbers[number % 10]);

        return string.Join("-", words);
    }
}