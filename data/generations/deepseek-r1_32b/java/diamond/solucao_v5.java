import java.util.ArrayList;
import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        List<String> result = new ArrayList<>();
        int size = 2 * (a - 'A' + 1) - 1;
        for (int i = 0; i < size; i++) {
            int level = Math.min(i, size - 1 - i);
            char letter = (char) ('A' + level);
            int leadingSpaces = (size - (2 * level + 1)) / 2;
            StringBuilder row = new StringBuilder();
            // Add leading spaces
            for (int j = 0; j < leadingSpaces; j++) {
                row.append(' ');
            }
            if (level == 0) {
                row.append(letter);
                // Add trailing spaces
                for (int j = 0; j < leadingSpaces; j++) {
                    row.append(' ');
                }
            } else {
                row.append(letter);
                int spacesBetween = size - 2 * leadingSpaces - 2;
                for (int j = 0; j < spacesBetween; j++) {
                    row.append(' ');
                }
                row.append(letter);
                // Add trailing spaces
                for (int j = 0; j < leadingSpaces; j++) {
                    row.append(' ');
                }
            }
            result.add(row.toString());
        }
        return result;
    }
}