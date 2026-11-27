import java.util.ArrayList;
import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        List<String> diamond = new ArrayList<>();
        int size = a - 'A' + 1;
        for (int i = 0; i < size; i++) {
            char letter = (char) ('A' + i);
            StringBuilder sb = new StringBuilder();
            for (int j = 0; j < size - i - 1; j++) {
                sb.append("·");
            }
            sb.append(letter);
            if (i > 0) {
                for (int j = 0; j < 2 * i - 1; j++) {
                    sb.append("·");
                }
                sb.append(letter);
            }
            for (int j = 0; j < size - i - 1; j++) {
                sb.append("·");
            }
            diamond.add(sb.toString());
        }
        for (int i = size - 2; i >= 0; i--) {
            diamond.add(diamond.get(i));
        }
        return diamond;
    }

}