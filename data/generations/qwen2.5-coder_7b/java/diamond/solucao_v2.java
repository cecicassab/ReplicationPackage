import java.util.ArrayList;
import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        List<String> diamond = new ArrayList<>();
        int n = (a - 'A') * 2 + 1;
        
        for (int i = 0; i < n; i++) {
            StringBuilder row = new StringBuilder();
            for (int j = 0; j < n; j++) {
                if (j == Math.abs(i - (n / 2))) {
                    row.append((char) ('A' + Math.abs(i - (n / 2))));
                } else {
                    row.append(' ');
                }
            }
            diamond.add(row.toString());
        }
        
        return diamond;
    }

}