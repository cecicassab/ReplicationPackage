import java.util.ArrayList;
import java.util.List;

class CryptoSquare {

    private String plaintext;
    private int length;
    private int rows;
    private int cols;

    CryptoSquare(String plaintext) {
        this.plaintext = normalize(plaintext);
        this.length = this.plaintext.length();
        calculateDimensions();
    }

    private String normalize(String text) {
        return text.replaceAll("[^a-zA-Z0-9]", "").toLowerCase();
    }

    private void calculateDimensions() {
        cols = (int) Math.ceil(Math.sqrt(length));
        rows = (int) Math.ceil((double) length / cols);
    }

    String getCiphertext() {
        List<String> encodedRows = new ArrayList<>();
        for (int i = 0; i < cols; i++) {
            StringBuilder column = new StringBuilder();
            for (int j = 0; j < rows; j++) {
                int index = j * cols + i;
                if (index < length) {
                    column.append(plaintext.charAt(index));
                }
            }
            encodedRows.add(column.toString());
        }
        return String.join(" ", encodedRows);
    }
}