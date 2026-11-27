public static class Say
{
    private static readonly string[] Units = { "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
    private static readonly string[] Tens = { "", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };
    private static readonly string[] Teen = { "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
    private static readonly string[] Thousands = { "", "thousand", "million", "billion" };

    public static string InEnglish(long number)
    {
        if (number == 0) return "zero";

        string result = "";
        int i = 0;

        while (number > 0)
        {
            if (number % 1000 != 0)
            {
                result = Helper(number % 1000) + (i > 0 ? " " + Thousands[i] + (number % 1000 != 1 ? "s" : "") : "") + " " + result;
            }
            number /= 1000;
            i++;
        }

        return result.Trim();
    }

    private static string Helper(long number)
    {
        if (number == 0) return "";
        else if (number < 10) return Units[number] + " ";
        else if (number < 20) return Teen[number - 10] + " ";
        else if (number < 100) return Tens[number / 10] + (number % 10 != 0 ? "-" + Units[number % 10] : "") + " ";
        else return Units[number / 100] + " hundred " + Helper(number % 100);
    }
}