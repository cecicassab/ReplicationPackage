using System;
using System.Text;

public static class Say
{
    private static readonly string[] UnitsMap = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
    private static readonly string[] TensMap = { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };
    private static readonly string[] ThousandsMap = { "", "thousand", "million", "billion" };

    public static string InEnglish(long number)
    {
        if (number == 0)
            return "zero";

        var words = new StringBuilder();
        int i = 0;

        while (number > 0)
        {
            if (number % 1000 != 0)
            {
                words.Insert(0, $"{Helper(number % 1000)} {ThousandsMap[i]} ");
            }
            number /= 1000;
            i++;
        }

        return words.ToString().Trim();
    }

    private static string Helper(long number)
    {
        if (number == 0)
            return "";
        else if (number < 20)
            return UnitsMap[number] + " ";
        else if (number < 100)
            return TensMap[number / 10] + " " + Helper(number % 10);
        else
            return UnitsMap[number / 100] + " hundred " + Helper(number % 100);
    }
}