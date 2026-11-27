public static class Say
{
    private static readonly string[] _numbers = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
    private static readonly string[] _teens = { "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
    private static readonly string[] _tens = { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

    public static string InEnglish(long number)
    {
        if (number == 0)
            return _numbers[0];

        var words = new List<string>();

        if (number < 0)
        {
            words.Add("negative");
            number *= -1;
        }

        if (number < 10)
            words.Add(_numbers[(int)number]);
        else if (number < 20)
            words.Add(_teens[(int)(number % 10)]);
        else if (number < 100)
        {
            words.Add(_tens[(int)(number / 10)]);
            words.Add(_numbers[(int)(number % 10)]);
        }
        else if (number < 1000)
        {
            words.Add(_numbers[(int)(number / 100)]);
            words.Add("hundred");
            words.Add(InEnglish(number % 100));
        }
        else if (number < 1000000)
        {
            words.Add(InEnglish(number / 1000));
            words.Add("thousand");
            words.Add(InEnglish(number % 1000));
        }
        else if (number < 1000000000)
        {
            words.Add(InEnglish(number / 1000000));
            words.Add("million");
            words.Add(InEnglish(number % 1000000));
        }
        else if (number < 1000000000000)
        {
            words.Add(InEnglish(number / 1000000000));
            words.Add("billion");
            words.Add(InEnglish(number % 1000000000));
        }
        else
        {
            words.Add(InEnglish(number / 1000000000000));
            words.Add("trillion");
            words.Add(InEnglish(number % 1000000000000));
        }

        return string.Join(" ", words);
    }
}