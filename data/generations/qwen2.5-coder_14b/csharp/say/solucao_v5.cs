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

        StringBuilder words = new StringBuilder();
        int i = 0;

        while (number > 0)
        {
            if (number % 1000 != 0)
            {
                words.Insert(0, ThreeDigitsInWords(number % 1000) + " " + ThousandsMap[i] + " ");
            }
            number /= 1000;
            i++;
        }

        return words.ToString().Trim();
    }

    private static string ThreeDigitsInWords(long number)
    {
        StringBuilder words = new StringBuilder();

        if (number >= 100)
        {
            words.Append(UnitsMap[number / 100] + " hundred ");
            number %= 100;
        }

        if (number >= 20)
        {
            words.Append(TensMap[number / 10] + " ");
            number %= 10;
        }

        if (number > 0)
        {
            words.Append(UnitsMap[number] + " ");
        }

        return words.ToString().Trim();
    }
}