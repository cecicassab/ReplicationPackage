import java.util.ArrayList;
import java.util.List;

public class Say {

    private static String[] ones = {
        "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine",
        "ten", "eleven", "twelve", "thirteen", "fourteen", "fifteen", "sixteen",
        "seventeen", "eighteen", "nineteen"
    };

    private static String[] tens = {
        "", "", "twenty", "thirty", "forty", "fifty", "sixty", "seventy", "eighty", "ninety"
    };

    private static String[] scales = {"", "thousand", "million", "billion"};

    public String say(long number) {
        if (number == 0) {
            return "zero";
        }

        List<String> parts = new ArrayList<>();
        int scaleIndex = 0;

        while (number > 0) {
            int chunk = (int) (number % 1000);
            number = number / 1000;
            String chunkStr = convertThreeDigits(chunk);
            if (!chunkStr.isEmpty()) {
                if (scaleIndex > 0) {
                    chunkStr += " " + scales[scaleIndex];
                }
                parts.add(0, chunkStr);
            }
            scaleIndex++;
        }

        return String.join(" ", parts);
    }

    private String convertThreeDigits(int num) {
        if (num == 0) {
            return "";
        }

        StringBuilder sb = new StringBuilder();
        int hundred = num / 100;
        int remainder = num % 100;

        if (hundred > 0) {
            sb.append(ones[hundred]).append(" hundred");
        }

        if (remainder > 0) {
            if (sb.length() > 0) {
                sb.append(" ");
            }
            if (remainder < 20) {
                sb.append(ones[remainder]);
            } else {
                int ten = remainder / 10;
                int one = remainder % 10;
                sb.append(tens[ten]);
                if (one > 0) {
                    sb.append("-").append(ones[one]);
                }
            }
        }

        return sb.toString();
    }
}