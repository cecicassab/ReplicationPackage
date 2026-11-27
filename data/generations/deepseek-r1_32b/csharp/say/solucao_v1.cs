using System;
using System.Collections.Generic;

public static class Say
{
    public static string InEnglish(long number)
    {
        if (number == 0)
            return "zero";

        List<string> scales = new List<string> { "", "thousand", "million", "billion" };
        List<string> parts = new List<string>();
        int scaleIndex = 0;

        while (number > 0)
        {
            long group = number % 1000;
            number = number / 1000;

            string groupWords = ConvertThreeDigits((int)group);
            if (groupWords != "")
            {
                if (scaleIndex > 0)
                    groupWords += " " + scales[scaleIndex];
                else
                    groupWords += scales[scaleIndex];
                parts.Add(groupWords);
            }

            scaleIndex++;
        }

        parts.Reverse();
        return string.Join(" ", parts);
    }

    private static string ConvertThreeDigits(int num)
    {
        if (num == 0)
            return "";

        string result = "";
        int hundreds = num / 100;
        int remainder = num % 100;

        if (hundreds > 0)
        {
            result += ConvertLessThanTwenty(hundreds) + " hundred";
            if (remainder > 0)
                result += " ";
        }

        string twoDigits = ConvertTwoDigits(remainder);
        if (twoDigits != "")
        {
            if (result != "")
                result += twoDigits;
            else
                result = twoDigits;
        }

        return result;
    }

    private static string ConvertTwoDigits(int num)
    {
        if (num == 0)
            return "";

        if (num < 20)
            return ConvertLessThanTwenty(num);
        else
        {
            int tens = num / 10;
            int ones = num % 10;
            string tensWord = ConvertTens(tens);
            if (ones == 0)
                return tensWord;
            else
                return tensWord + "-" + ConvertLessThanTwenty(ones);
        }
    }

    private static string ConvertLessThanTwenty(int num)
    {
        string[] lessThanTwenty = {
            "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
            "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen",
            "seventeen", "eighteen", "nineteen"
        };
        return lessThanTwenty[num];
    }

    private static string ConvertTens(int num)
    {
        string[] tens = {
            "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"
        };
        return tens[num];
    }
}