public class Say {

    private static final String[] belowTwenty = {
        "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten",
        "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"
    };

    private static final String[] tens = {
        "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"
    };

    private static final String[] thousands = {
        "", "thousand", "million", "billion"
    };

    public String say(long number) {
        if (number == 0) {
            return belowTwenty[0];
        }

        StringBuilder result = new StringBuilder();
        int thousandIndex = 0;

        while (number > 0) {
            if (number % 1000 != 0) {
                result.insert(0, helper(number % 1000) + (thousands[thousandIndex].isEmpty() ? "" : " " + thousands[thousandIndex]) + " ");
            }
            number /= 1000;
            thousandIndex++;
        }

        return result.toString().trim();
    }

    private String helper(long num) {
        if (num == 0) {
            return "";
        } else if (num < 20) {
            return belowTwenty[(int) num];
        } else if (num < 100) {
            return tens[(int) (num / 10)] + (num % 10 != 0 ? "-" + belowTwenty[(int) (num % 10)] : "");
        } else {
            return belowTwenty[(int) (num / 100)] + " hundred" + (num % 100 != 0 ? " " + helper(num % 100) : "");
        }
    }
}