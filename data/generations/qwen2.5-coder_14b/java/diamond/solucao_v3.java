import java.util.ArrayList;
import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        List<String> diamond = new ArrayList<>();
        int n = a - 'A';
        int width = 2 * n + 1;

        for (int i = 0; i <= n; i++) {
            StringBuilder row = new StringBuilder();
            char letter = (char) ('A' + i);
            int spaces = n - i;
            for (int j = 0; j < spaces; j++) {
                row.append("·");
            }
            row.append(letter);
            for (int j = 0; j < 2 * i; j++) {
                row.append("·");
            }
            if (i != 0) {
                row.append(letter);
            }
            for (int j = 0; j < spaces; j++) {
                row.append("·");
            }
            diamond.add(row.toString());
        }

        for (int i = n - 1; i >= 0; i--) {
            diamond.add(diamond.get(i));
        }

        return diamond;
    }

}