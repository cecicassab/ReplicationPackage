public static class Say
{
    public static string InEnglish(long number)
    {
        var words = new[] { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
        var tens = new[] { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

        if (number == 0)
            return words[0];

        var result = "";
        if ((number / 1000000000) > 0)
        {
            result += words[(int)(number / 1000000000)] + " billion ";
            number %= 1000000000;
        }
        if ((number / 1000000) > 0)
        {
            result += words[(int)(number / 1000000)] + " million ";
            number %= 1000000;
        }
        if ((number / 1000) > 0)
        {
            result += words[(int)(number / 1000)] + " thousand ";
            number %= 1000;
        }

        if (number > 0)
        {
            if (result != "")
                result += "and ";

            if (number < 20)
                result += words[(int)number];
            else
            {
                result += tens[(int)(number / 10)];
                if ((number % 10) > 0)
                    result += "-" + words[(int)(number % 10)];
            }
        }

        return result;
    }
}