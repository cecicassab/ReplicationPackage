public class Say {

    private static final String[] LESS_THAN_20 = {
        "", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
        "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"
    };

    private static final String[] TENS = {
        "", "ten", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"
    };

    private static final String[] THOUSANDS = {
        "", "thousand", "million", "billion"
    };

    public String say(long number) {
        if (number == 0) {
            return "zero";
        }

        StringBuilder sb = new StringBuilder();
        int i = 0;

        while (number > 0) {
            if (number % 1000 != 0) {
                sb.insert(0, helper(number % 1000) + THOUSANDS[i] + " ");
            }
            number /= 1000;
            i++;
        }

        return sb.toString().trim();
    }

    private String helper(long number) {
        if (number == 0) {
            return "";
        } else if (number < 20) {
            return LESS_THAN_20[(int) number] + " ";
        } else if (number < 100) {
            return TENS[(int) number / 10] + " " + helper(number % 10);
        } else {
            return LESS_THAN_20[(int) number / 100] + " hundred " + helper(number % 100);
        }
    }
}