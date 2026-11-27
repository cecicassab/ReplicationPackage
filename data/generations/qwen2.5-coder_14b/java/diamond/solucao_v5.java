import java.util.ArrayList;
import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        List<String> diamond = new ArrayList<>();
        int n = a - 'A' + 1;
        
        for (int i = 0; i < n; i++) {
            StringBuilder row = new StringBuilder();
            char letter = (char) ('A' + i);
            
            // Add leading spaces
            for (int j = 0; j < n - i - 1; j++) {
                row.append(" ");
            }
            
            // Add letter
            row.append(letter);
            
            // Add spaces between letters
            for (int j = 0; j < 2 * i; j++) {
                row.append(" ");
            }
            
            // Add second letter if not the first row
            if (i != 0) {
                row.append(letter);
            }
            
            // Add trailing spaces
            for (int j = 0; j < n - i - 1; j++) {
                row.append(" ");
            }
            
            diamond.add(row.toString());
        }
        
        // Add the bottom half of the diamond
        for (int i = n - 2; i >= 0; i--) {
            diamond.add(diamond.get(i));
        }
        
        return diamond;
    }

}