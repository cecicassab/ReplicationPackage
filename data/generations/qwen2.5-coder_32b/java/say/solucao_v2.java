public class Say {

    private static final String[] LESS_THAN_20 = {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"};
    private static final String[] TENS = {"", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"};
    private static final String[] THOUSANDS = {"", "thousand", "million", "billion"};

    public String say(long number) {
        if (number == 0) {
            return "zero";
        }
        String result = "";
        int index = 0;
        while (number > 0) {
            if (number % 1000 != 0) {
                result = helper(number % 1000) + THOUSANDS[index] + " " + result;
            }
            number /= 1000;
            index++;
        }
        return result.trim();
    }

    private String helper(long num) {
        if (num == 0) {
            return "";
        } else if (num < 20) {
            return LESS_THAN_20[(int) num] + " ";
        } else if (num < 100) {
            return TENS[(int) (num / 10)] + " " + helper(num % 10);
        } else {
            return LESS_THAN_20[(int) (num / 100)] + " hundred " + helper(num % 100);
        }
    }
}