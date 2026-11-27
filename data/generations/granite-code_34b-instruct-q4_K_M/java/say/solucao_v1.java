public class Say {

    public String say(long number) {
        if (number == 0) {
            return "zero";
        }
        if (number < 0 || number > 999999999999L) {
            throw new IllegalArgumentException("Number must be between 0 and 999,999,999,999");
        }
        String[] numbers = {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"};
        String[] tens = {"", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"};
        String[] scales = {"", "thousand", "million", "billion"};
        StringBuilder result = new StringBuilder();
        int scale = 0;
        while (number > 0) {
            long current = number % 1000;
            if (current != 0) {
                if (scale > 0) {
                    result.insert(0, " ");
                }
                if (current < 20) {
                    result.insert(0, numbers[(int) current]);
                } else {
                    result.insert(0, numbers[(int) (current % 10)]);
                    result.insert(0, "-");
                    result.insert(0, tens[(int) (current / 10)]);
                }
                if (scale > 0) {
                    result.insert(0, " ");
                    result.insert(0, scales[scale]);
                }
            }
            number /= 1000;
            scale++;
        }
        return result.toString();
    }
}