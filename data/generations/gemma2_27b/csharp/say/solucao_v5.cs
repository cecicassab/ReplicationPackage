public static class Say
{
    private static readonly string[] belowTwenty = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
    private static readonly string[] belowHundred = { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };
    private static readonly string[] overHundred = { "", "thousand", "million", "billion", "trillion" };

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
                result = ConvertChunk(number % 1000) + " " + overHundred[i] + " " + result;
            }
            number /= 1000;
            i++;
        }

        return result.Trim();
    }

    private static string ConvertChunk(long chunk)
    {
        if (chunk < 20)
        {
            return belowTwenty[chunk];
        }
        else if (chunk < 100)
        {
            return belowHundred[chunk / 10] + (chunk % 10 == 0 ? "" : " " + belowTwenty[chunk % 10]);
        }
        else
        {
            return belowTwenty[chunk / 100] + " hundred" + (chunk % 100 == 0 ? "" : " " + ConvertChunk(chunk % 100));
        }
    }
}