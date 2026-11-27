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
        int index = 0;

        while (number > 0)
        {
            if (number % 1000 != 0)
            {
                result = ConvertChunk(number % 1000) + " " + OverHundred[index] + " " + result;
            }
            number /= 1000;
            index++;
        }

        return result.Trim();
    }

    private static string ConvertChunk(long chunk)
    {
        if (chunk < 20)
        {
            return BelowTwenty[chunk];
        }
        else if (chunk < 100)
        {
            return BelowHundred[chunk / 10] + (chunk % 10 != 0 ? "-" + BelowTwenty[chunk % 10] : "");
        }
        else
        {
            return BelowTwenty[chunk / 100] + " hundred" + (chunk % 100 != 0 ? " " + ConvertChunk(chunk % 100) : "");
        }
    }
}