public static class Say
{
    public static string InEnglish(long number)
    {
        if (number == 0) return "zero";

        string[] unitsMap = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
        string[] tensMap = { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

        string Words(long n)
        {
            if (n < 20) return unitsMap[n];
            else if (n < 100) return tensMap[n / 10] + (n % 10 != 0 ? "-" + unitsMap[n % 10] : "");
            else if (n < 1000) return unitsMap[n / 100] + " hundred" + (n % 100 != 0 ? " " + Words(n % 100) : "");
            else if (n < 1000000) return Words(n / 1000) + " thousand" + (n % 1000 != 0 ? " " + Words(n % 1000) : "");
            else if (n < 1000000000) return Words(n / 1000000) + " million" + (n % 1000000 != 0 ? " " + Words(n % 1000000) : "");
            else return Words(n / 1000000000) + " billion" + (n % 1000000000 != 0 ? " " + Words(n % 1000000000) : "");
        }

        return Words(number).Trim();
    }
}