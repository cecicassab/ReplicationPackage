public class Say {

    private static final String[] LESS_THAN_TWENTY = {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"};
    private static final String[] TENS = {"", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"};
    private static final String[] THOUSANDS = {"", "thousand", "million", "billion"};

    public String say(long number) {
        if (number == 0) {
            return "zero";
        }

        StringBuilder result = new StringBuilder();
        int index = 0;

        while (number > 0) {
            if (number % 1000 != 0) {
                result.insert(0, helper(number % 1000) + " " + THOUSANDS[index] + " ");
            }
            number /= 1000;
            index++;
        }

        return result.toString().trim();
    }

    private String helper(long number) {
        if (number == 0) {
            return "";
        } else if (number < 20) {
            return LESS_THAN_TWENTY[(int) number];
        } else if (number < 100) {
            return TENS[(int) (number / 10)] + (number % 10 != 0 ? "-" + LESS_THAN_TWENTY[(int) (number % 10)] : "");
        } else {
            return LESS_THAN_TWENTY[(int) (number / 100)] + " hundred" + (number % 100 != 0 ? " " + helper(number % 100) : "");
        }
    }
}