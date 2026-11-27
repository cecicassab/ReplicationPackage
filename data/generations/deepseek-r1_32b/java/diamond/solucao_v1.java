import java.util.ArrayList;
import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        int n = a - 'A' + 1;
        int height = 2 * n - 1;
        List<String> result = new ArrayList<>();

        for (int i = 0; i < height; i++) {
            int currentLevel;
            if (i < n - 1) {
                currentLevel = i;
            } else {
                currentLevel = 2 * (n - 1) - i;
            }

            char currentChar;
            if (i < n - 1) {
                currentChar = (char) ('A' + i);
            } else {
                currentChar = (char) ('A' + (2 * (n - 1) - i));
            }

            int numLetters;
            if (i == 0 || i == height - 1) {
                numLetters = 1;
            } else {
                numLetters = 2;
            }

            String letters;
            if (numLetters == 1) {
                letters = String.valueOf(currentChar);
            } else {
                int distance = 2 * currentLevel - 1;
                letters = currentChar + " ".repeat(distance) + currentChar;
            }

            int width = 2 * n - 1;
            int lettersLength = letters.length();
            int leading = (width - lettersLength) / 2;
            String spaces = " ".repeat(leading);

            String row = spaces + letters + spaces;
            result.add(row);
        }

        return result;
    }
}