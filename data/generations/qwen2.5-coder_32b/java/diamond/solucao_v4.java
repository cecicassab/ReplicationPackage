import java.util.ArrayList;
import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        List<String> diamond = new ArrayList<>();
        int size = 2 * (a - 'A') + 1;
        int mid = size / 2;

        for (int i = 0; i < size; i++) {
            StringBuilder row = new StringBuilder();
            for (int j = 0; j < size; j++) {
                char currentChar = ' ';
                int distanceFromMid = Math.abs(mid - i);
                if (j == mid - distanceFromMid || j == mid + distanceFromMid) {
                    currentChar = (char) ('A' + distanceFromMid);
                }
                row.append(currentChar);
            }
            diamond.add(row.toString());
        }

        return diamond;
    }

}