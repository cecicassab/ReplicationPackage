import java.util.ArrayList;
import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        List<String> diamond = new ArrayList<>();
        int n = (a - 'A') * 2 + 1;
        int mid = n / 2;

        for (int i = 0; i < n; i++) {
            StringBuilder row = new StringBuilder();
            for (int j = 0; j < n; j++) {
                if (j == mid + Math.abs(mid - i)) {
                    row.append((char) ('A' + Math.abs(mid - i)));
                } else {
                    row.append(' ');
                }
            }
            diamond.add(row.toString());
        }

        return diamond;
    }

}