public class Say {

    public String say(long number) {
        String[] ones = {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"};
        String[] tens = {"", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"};

        if (number == 0) {
            return "zero";
        }

        String result = "";
        if (number < 0) {
            result += "negative ";
            number = Math.abs(number);
        }

        if (number < 20) {
            result += ones[(int) number];
        } else if (number < 100) {
            result += tens[(int) (number / 10)];
            if (number % 10 != 0) {
                result += "-" + ones[(int) (number % 10)];
            }
        } else if (number < 1000) {
            result += ones[(int) (number / 100)] + " hundred";
            if (number % 100 != 0) {
                result += " " + say(number % 100);
            }
        } else if (number < 1000000) {
            result += say(number / 1000) + " thousand";
            if (number % 1000 != 0) {
                result += " " + say(number % 1000);
            }
        } else if (number < 1000000000) {
            result += say(number / 1000000) + " million";
            if (number % 1000000 != 0) {
                result += " " + say(number % 1000000);
            }
        } else if (number < 1000000000000) {
            result += say(number / 1000000000) + " billion";
            if (number % 1000000000 != 0) {
                result += " " + say(number % 1000000000);
            }
        }

        return result;
    }
}