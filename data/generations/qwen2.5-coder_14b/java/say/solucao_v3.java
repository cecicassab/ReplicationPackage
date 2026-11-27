public class Say {

    private static final String[] LESS_THAN_TWENTY = {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"};
    private static final String[] TENS = {"", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"};
    private static final String[] THOUSANDS = {"", "thousand", "million", "billion"};

    public String say(long number) {
        if (number == 0) {
            return "zero";
        }

        StringBuilder words = new StringBuilder();
        int thousandIndex = 0;

        while (number > 0) {
            if (number % 1000 != 0) {
                words.insert(0, helper(number % 1000) + " " + THOUSANDS[thousandIndex] + " ");
            }
            number /= 1000;
            thousandIndex++;
        }

        return words.toString().trim();
    }

    private String helper(long number) {
        StringBuilder words = new StringBuilder();

        if (number >= 100) {
            words.append(LESS_THAN_TWENTY[(int) (number / 100)]).append(" hundred ");
            number %= 100;
        }

        if (number >= 20) {
            words.append(TENS[(int) (number / 10)]).append(" ");
            number %= 10;
        }

        if (number > 0) {
            words.append(LESS_THAN_TWENTY[(int) number]).append(" ");
        }

        return words.toString().trim();
    }
}