public static class Say
{
    private static readonly Dictionary<int, string> _singleDigits = new Dictionary<int, string>
    {
        { 0, "zero" },
        { 1, "one" },
        { 2, "two" },
        { 3, "three" },
        { 4, "four" },
        { 5, "five" },
        { 6, "six" },
        { 7, "seven" },
        { 8, "eight" },
        { 9, "nine" }
    };

    private static readonly Dictionary<int, string> _teens = new Dictionary<int, string>
    {
        { 10, "ten" },
        { 11, "eleven" },
        { 12, "twelve" },
        { 13, "thirteen" },
        { 14, "fourteen" },
        { 15, "fifteen" },
        { 16, "sixteen" },
        { 17, "seventeen" },
        { 18, "eighteen" },
        { 19, "nineteen" }
    };

    private static readonly string[] _tens = { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

    private static readonly string[] _largeNumbers = { "", "thousand", "million", "billion", "trillion" };

    public static string InEnglish(long number)
    {
        if (number == 0)
        {
            return "zero";
        }

        if (number < 0)
        {
            return "negative " + InEnglish(-number);
        }

        string result = "";
        int index = 0;

        while (number > 0)
        {
            if (number % 1000 != 0)
            {
                result = ConvertChunk(number % 1000) + " " + _largeNumbers[index] + " " + result;
            }
            number /= 1000;
            index++;
        }

        return result.Trim();
    }

    private static string ConvertChunk(long chunk)
    {
        if (chunk < 10)
        {
            return _singleDigits[chunk];
        }
        else if (chunk < 20)
        {
            return _teens[chunk];
        }
        else if (chunk < 100)
        {
            return _tens[chunk / 10] + (chunk % 10 != 0 ? " " + _singleDigits[chunk % 10] : "");
        }
        else
        {
            return _singleDigits[chunk / 100] + " hundred " + ConvertChunk(chunk % 100);
        }
    }
}