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
            else return unitsMap[n / 100] + " hundred" + (n % 100 != 0 ? " " + Words(n % 100) : "");
        }

        string result = "";

        if ((number / 1000000000) > 0)
        {
            result += Words(number / 1000000000) + " billion";
            number %= 1000000000;
            if (number > 0) result += " ";
        }

        if ((number / 1000000) > 0)
        {
            result += Words(number / 1000000) + " million";
            number %= 1000000;
            if (number > 0) result += " ";
        }

        if ((number / 1000) > 0)
        {
            result += Words(number / 1000) + " thousand";
            number %= 1000;
            if (number > 0) result += " ";
        }

        if (number > 0) result += Words(number);

        return result;
    }
}