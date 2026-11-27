public static class Say
{
    public static string InEnglish(long number)
    {
        if (number == 0) return "zero";
        if (number < 0 || number > 999999999999) return "Please enter a number between 0 and 999,999,999,999.";

        var words = new[] { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen" };
        var tens = new[] { "zero", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety" };

        var numberString = number.ToString();
        var numberWords = new List<string>();

        if (numberString.Length == 12)
        {
            numberWords.Add(words[int.Parse(numberString.Substring(0, 1))]);
            numberWords.Add("trillion");
            numberString = numberString.Substring(1);
        }

        if (numberString.Length == 9)
        {
            numberWords.Add(words[int.Parse(numberString.Substring(0, 1))]);
            numberWords.Add("million");
            numberString = numberString.Substring(1);
        }

        if (numberString.Length == 6)
        {
            numberWords.Add(words[int.Parse(numberString.Substring(0, 1))]);
            numberWords.Add("thousand");
            numberString = numberString.Substring(1);
        }

        if (numberString.Length == 3)
        {
            if (int.Parse(numberString) == 100)
            {
                numberWords.Add("one hundred");
            }
            else
            {
                numberWords.Add(words[int.Parse(numberString.Substring(0, 1))]);
                numberWords.Add("hundred");
            }
            numberString = numberString.Substring(1);
        }

        if (int.Parse(numberString) > 19)
        {
            numberWords.Add(tens[int.Parse(numberString.Substring(0, 1))]);
            if (int.Parse(numberString.Substring(1)) != 0)
            {
                numberWords.Add(words[int.Parse(numberString.Substring(1))]);
            }
        }
        else
        {
            numberWords.Add(words[int.Parse(numberString)]);
        }

        return string.Join(" ", numberWords);
    }
}