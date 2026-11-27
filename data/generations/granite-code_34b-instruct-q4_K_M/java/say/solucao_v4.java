public class Say {

    public String say(long number) {
        String[] ones = {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
        String[] teens = {"", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"};
        String[] tens = {"", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"};

        if (number == 0) {
            return "zero";
        }

        String result = "";
        if (number >= 1000000000) {
            result += ones[(int) (number / 1000000000)] + " billion ";
            number %= 1000000000;
        }
        if (number >= 1000000) {
            result += ones[(int) (number / 1000000)] + " million ";
            number %= 1000000;
        }
        if (number >= 1000) {
            result += ones[(int) (number / 1000)] + " thousand ";
            number %= 1000;
        }
        if (number >= 100) {
            result += ones[(int) (number / 100)] + " hundred ";
            number %= 100;
        }
        if (number >= 20) {
            result += tens[(int) (number / 10)];
            number %= 10;
        }
        if (number > 0) {
            if (!result.isEmpty()) {
                result += "-";
            }
            result += ones[(int) number];
        }

        return result;
    }
}