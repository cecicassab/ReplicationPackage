import java.util.ArrayList;
import java.util.List;

class CryptoSquare {

    private String normalizedText;
    private int rows;
    private int cols;

    CryptoSquare(String plaintext) {
        this.normalizedText = plaintext.replaceAll("[^a-zA-Z0-9]", "").toLowerCase();
        int length = normalizedText.length();
        int r = (int) Math.sqrt(length);
        int c = (int) Math.ceil((double) length / r);
        while (r * c < length) {
            if (c >= r) {
                r++;
            } else {
                c++;
            }
        }
        this.rows = r;
        this.cols = c;
    }

    String getCiphertext() {
        List<StringBuilder> columns = new ArrayList<>();
        for (int i = 0; i < cols; i++) {
            columns.add(new StringBuilder());
        }
        for (int i = 0; i < normalizedText.length(); i++) {
            columns.get(i % cols).append(normalizedText.charAt(i));
        }
        StringBuilder ciphertext = new StringBuilder();
        for (StringBuilder column : columns) {
            ciphertext.append(column).append(" ");
        }
        return ciphertext.toString().trim();
    }

}