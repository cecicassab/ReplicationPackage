import java.util.ArrayList;
import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        List<String> diamond = new ArrayList<>();
        int size = a - 'A' + 1;
        for (int i = 0; i < size; i++) {
            diamond.add(buildLine(i, size, a));
        }
        for (int i = size - 2; i >= 0; i--) {
            diamond.add(buildLine(i, size, a));
        }
        return diamond;
    }

    private String buildLine(int i, int size, char a) {
        int spaces = size - i - 1;
        int letters = i + 1;
        StringBuilder line = new StringBuilder();
        for (int j = 0; j < spaces; j++) {
            line.append(' ');
        }
        for (int j = 0; j < letters; j++) {
            line.append((char) (a - letters + j + 1));
        }
        for (int j = letters; j > 0; j--) {
            line.append((char) (a - letters + j + 1));
        }
        for (int j = 0; j < spaces; j++) {
            line.append(' ');
        }
        return line.toString();
    }

}