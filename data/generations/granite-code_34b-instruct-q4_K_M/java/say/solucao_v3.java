public class Say {

    public String say(long number) {
        String[] ones = {"", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"};
        String[] tens = {"", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"};
        String[] teens = {"", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen", "seventeen", "eighteen", "nineteen"};
        String[] scales = {"", "thousand", "million", "billion"};

        if (number == 0) {
            return "zero";
        }

        String result = "";
        int scale = 0;
        while (number > 0) {
            long current = number % 1000;
            if (current != 0) {
                String sayCurrent = sayCurrent(current, ones, tens, teens);
                if (scale > 0) {
                    sayCurrent += " " + scales[scale];
                }
                result = sayCurrent + (result.isEmpty() ? "" : " " + result);
            }
            number /= 1000;
            scale++;
        }
        return result;
    }

    private String sayCurrent(long current, String[] ones, String[] tens, String[] teens) {
        if (current < 20) {
            return ones[(int) current];
        } else if (current < 100) {
            int tensNumber = (int) (current / 10);
            int onesNumber = (int) (current % 10);
            return tens[tensNumber] + (onesNumber == 0 ? "" : "-" + ones[onesNumber]);
        } else {
            int onesNumber = (int) (current % 10);
            int teensNumber = (int) ((current / 10) % 10);
            return teens[teensNumber] + " " + ones[onesNumber];
        }
    }
}