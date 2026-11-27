using System;
using System.Collections.Generic;

public static class Say
{
    private static readonly string[] UnitsMap = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
    private static readonly string[] TensMap = { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };
    private static readonly string[] ThousandsMap = { "", "thousand", "million", "billion" };

    public static string InEnglish(long number)
    {
        if (number == 0)
            return "zero";

        var words = new List<string>();
        int i = 0;

        while (number > 0)
        {
            if (number % 1000 != 0)
            {
                words.Insert(0, ThreeDigitsHelper((int)(number % 1000)) + ThousandsMap[i]);
            }
            number /= 1000;
            i++;
        }

        return string.Join(" ", words);
    }

    private static string ThreeDigitsHelper(int number)
    {
        if (number == 0)
            return "";

        var words = new List<string>();

        if (number >= 100)
        {
            words.Add(UnitsMap[number / 100] + " hundred");
            number %= 100;
        }

        if (number >= 20)
        {
            words.Add(TensMap[number / 10]);
            number %= 10;
        }

        if (number > 0)
        {
            words.Add(UnitsMap[number]);
        }

        return string.Join(" ", words);
    }
}