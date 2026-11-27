public static class Say
{
    public static string InEnglish(long number)
    {
        if (number == 0) return "zero";

        string[] unitsMap = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
        string[] tensMap = { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

        string NumberToWords(long num)
        {
            if (num < 20)
                return unitsMap[num];
            else if (num < 100)
                return tensMap[num / 10] + (num % 10 != 0 ? "-" + unitsMap[num % 10] : "");
            else if (num < 1000)
                return unitsMap[num / 100] + " hundred" + (num % 100 != 0 ? " " + NumberToWords(num % 100) : "");
            else if (num < 1000000)
                return NumberToWords(num / 1000) + " thousand" + (num % 1000 != 0 ? " " + NumberToWords(num % 1000) : "");
            else if (num < 1000000000)
                return NumberToWords(num / 1000000) + " million" + (num % 1000000 != 0 ? " " + NumberToWords(num % 1000000) : "");
            else
                return NumberToWords(num / 1000000000) + " billion" + (num % 1000000000 != 0 ? " " + NumberToWords(num % 1000000000) : "");
        }

        return NumberToWords(number).Trim();
    }
}