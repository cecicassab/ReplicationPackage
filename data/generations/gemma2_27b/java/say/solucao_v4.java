public class Say {

    private static final String[] belowTwenty = {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven",
            "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"};
    private static final String[] belowHundred = {"", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"};
    private static final String[] overHundred = {"", "thousand", "million", "billion"};

    public String say(long number) {
        if (number < 0) {
            return "negative " + say(-number);
        } else if (number == 0) {
            return "zero";
        }

        StringBuilder result = new StringBuilder();
        int index = 0;

        while (number > 0) {
            if (number % 1000 != 0) {
                result.insert(0, sayChunk(number % 1000) + " " + overHundred[index] + " ");
            }
            number /= 1000;
            index++;
        }

        return result.toString().trim();
    }

    private String sayChunk(long number) {
        if (number < 20) {
            return belowTwenty[(int) number];
        } else if (number < 100) {
            return belowHundred[(int) (number / 10)] + " " + sayChunk(number % 10);
        } else {
            return belowTwenty[(int) (number / 100)] + " hundred " + sayChunk(number % 100);
        }
    }
}