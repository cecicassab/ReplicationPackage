import java.util.ArrayList;
import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        List<String> diamond = new ArrayList<>();
        int n = a - 'A' + 1;
        
        for (int i = 0; i < n; i++) {
            char currentChar = (char) ('A' + i);
            StringBuilder row = new StringBuilder();
            
            // Add leading spaces
            for (int j = 0; j < n - i - 1; j++) {
                row.append("·");
            }
            
            // Add the character
            row.append(currentChar);
            
            // Add spaces between characters
            for (int j = 0; j < 2 * i; j++) {
                row.append("·");
            }
            
            // Add the character again if it's not 'A'
            if (i != 0) {
                row.append(currentChar);
            }
            
            // Add trailing spaces
            for (int j = 0; j < n - i - 1; j++) {
                row.append("·");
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