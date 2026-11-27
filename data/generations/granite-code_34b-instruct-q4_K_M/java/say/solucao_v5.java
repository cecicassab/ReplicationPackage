public class Say {

    public String say(long number) {
        String[] ones = {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"};
        String[] tens = {"", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"};
        String[] scales = {"", "thousand", "million", "billion"};

        if (number == 0) return "zero";

        StringBuilder result = new StringBuilder();

        for (int i = 0; i < scales.length; i++) {
            long scale = (long) Math.pow(1000, i);
            if (number < scale) continue;
            long num = number / scale;
            if (num > 0) {
                if (result.length() > 0) result.append(" ");
                if (scale > 1 && num == 1) {
                    result.append(scales[i]);
                } else {
                    result.append(say(num));
                    if (scale > 1) result.append(" " + scales[i]);
                }
            }
            number -= num * scale;
        }

        int num = (int) (number % 100);
        if (num > 0) {
            if (result.length() > 0) result.append(" ");
            if (num < 20) {
                result.append(ones[num]);
            } else {
                result.append(tens[num / 10]);
                if (num % 10 > 0) result.append("-" + ones[num % 10]);
            }
        }

        return result.toString();
    }
}