import java.util.ArrayList;
import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        int size = 2 * (a - 'A') + 1;
        int center = size / 2;
        List<String> result = new ArrayList<>();

        for (int i = 0; i < size; i++) {
            char[] row = new char[size];
            for (int j = 0; j < size; j++) {
                row[j] = ' ';
            }
            int level = Math.min(i, size - 1 - i);
            char currentChar = (char) ('A' + level);
            if (i == 0 || i == size - 1) {
                row[center] = currentChar;
            } else {
                int pos1 = center - level;
                int pos2 = center + level;
                row[pos1] = currentChar;
                row[pos2] = currentChar;
            }
            result.add(new String(row));
        }

        return result;
    }
}