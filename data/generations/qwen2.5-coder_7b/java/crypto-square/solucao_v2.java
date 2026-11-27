import java.util.ArrayList;
import java.util.List;

class CryptoSquare {

    private String normalizedText;
    private int rows;
    private int columns;

    CryptoSquare(String plaintext) {
        this.normalizedText = plaintext.replaceAll("[^a-zA-Z]", "").toLowerCase();
        int length = normalizedText.length();
        int r = (int) Math.floor(Math.sqrt(length));
        int c = (int) Math.ceil((double) length / r);
        while (r * c < length || c - r > 1) {
            if (r * c < length) {
                r++;
            } else {
                c--;
            }
        }
        this.rows = r;
        this.columns = c;
    }

    String getCiphertext() {
        List<StringBuilder> rows = new ArrayList<>();
        for (int i = 0; i < rows; i++) {
            rows.add(new StringBuilder());
        }
        for (int i = 0; i < normalizedText.length(); i++) {
            rows.get(i % rows).append(normalizedText.charAt(i));
        }
        StringBuilder ciphertext = new StringBuilder();
        for (int i = 0; i < columns; i++) {
            for (int j = 0; j < rows; j++) {
                if (i < rows.get(j).length()) {
                    ciphertext.append(rows.get(j).charAt(i));
                } else {
                    ciphertext.append(' ');
                }
            }
            if (i < columns - 1) {
                ciphertext.append(' ');
            }
        }
        return ciphertext.toString();
    }

}