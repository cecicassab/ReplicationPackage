public static class Say
{
    private static readonly string[] BelowTwenty = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
    private static readonly string[] BelowHundred = { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };
    private static readonly string[] OverHundred = { "", "thousand", "million", "billion", "trillion" };

    public static string InEnglish(long number)
    {
        if (number < 0)
        {
            return "minus " + InEnglish(-number);
        }
        if (number == 0)
        {
            return "zero";
        }

        string result = "";
        int i = 0;

        while (number > 0)
        {
            if (number % 1000 != 0)
            {
                result = ConvertChunk(number % 1000) + " " + OverHundred[i] + " " + result;
            }
            number /= 1000;
            i++;
        }

        return result.Trim();
    }

    private static string ConvertChunk(long number)
    {
        if (number < 20)
        {
            return BelowTwenty[number];
        }
        else if (number < 100)
        {
            return BelowHundred[number / 10] + (number % 10 == 0 ? "" : " " + BelowTwenty[number % 10]);
        }
        else
        {
            return BelowTwenty[number / 100] + " hundred" + (number % 100 == 0 ? "" : " " + ConvertChunk(number % 100));
        }
    }
}