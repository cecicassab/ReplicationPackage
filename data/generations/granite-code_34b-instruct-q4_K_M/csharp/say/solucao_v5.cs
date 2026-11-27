public static class Say
{
    public static string InEnglish(long number)
    {
        if (number == 0) return "zero";
        if (number < 0 || number > 999999999999) return "";

        var words = new[] { "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
        var tens = new[] { "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

        var numStr = number.ToString();
        var result = "";

        if (number < 20)
        {
            result = words[(int)number];
        }
        else if (number < 100)
        {
            result = tens[numStr[0] - '0'];
            if (numStr[1] != '0')
            {
                result += "-" + words[numStr[1] - '0'];
            }
        }
        else if (number < 1000)
        {
            result = words[numStr[0] - '0'] + " hundred";
            if (numStr[1] != '0' || numStr[2] != '0')
            {
                result += " " + InEnglish(long.Parse(numStr.Substring(1)));
            }
        }
        else if (number < 1000000)
        {
            result = InEnglish(long.Parse(numStr.Substring(0, numStr.Length - 3))) + " thousand";
            if (numStr[numStr.Length - 3] != '0' || numStr[numStr.Length - 2] != '0' || numStr[numStr.Length - 1] != '0')
            {
                result += " " + InEnglish(long.Parse(numStr.Substring(numStr.Length - 3)));
            }
        }
        else if (number < 1000000000)
        {
            result = InEnglish(long.Parse(numStr.Substring(0, numStr.Length - 6))) + " million";
            if (numStr[numStr.Length - 6] != '0' || numStr[numStr.Length - 5] != '0' || numStr[numStr.Length - 4] != '0' || numStr[numStr.Length - 3] != '0' || numStr[numStr.Length - 2] != '0' || numStr[numStr.Length - 1] != '0')
            {
                result += " " + InEnglish(long.Parse(numStr.Substring(numStr.Length - 6)));
            }
        }
        else if (number < 1000000000000)
        {
            result = InEnglish(long.Parse(numStr.Substring(0, numStr.Length - 9))) + " billion";
            if (numStr[numStr.Length - 9] != '0' || numStr[numStr.Length - 8] != '0' || numStr[numStr.Length - 7] != '0' || numStr[numStr.Length - 6] != '0' || numStr[numStr.Length - 5] != '0' || numStr[numStr.Length - 4] != '0' || numStr[numStr.Length - 3] != '0' || numStr[numStr.Length - 2] != '0' || numStr[numStr.Length - 1] != '0')
            {
                result += " " + InEnglish(long.Parse(numStr.Substring(numStr.Length - 9)));
            }
        }
        else
        {
            result = InEnglish(long.Parse(numStr.Substring(0, numStr.Length - 12))) + " trillion";
            if (numStr[numStr.Length - 12] != '0' || numStr[numStr.Length - 11] != '0' || numStr[numStr.Length - 10] != '0' || numStr[numStr.Length - 9] != '0' || numStr[numStr.Length - 8] != '0' || numStr[numStr.Length - 7] != '0' || numStr[numStr.Length - 6] != '0' || numStr[numStr.Length - 5] != '0' || numStr[numStr.Length - 4] != '0' || numStr[numStr.Length - 3] != '0' || numStr[numStr.Length - 2] != '0' || numStr[numStr.Length - 1] != '0')
            {
                result += " " + InEnglish(long.Parse(numStr.Substring(numStr.Length - 12)));
            }
        }

        return result;
    }
}