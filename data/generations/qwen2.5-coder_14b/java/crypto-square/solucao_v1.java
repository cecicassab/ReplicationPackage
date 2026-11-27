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
        StringBuilder ciphertext = new StringBuilder();
        for (int col = 0; col < cols; col++) {
            for (int row = 0; row < rows; row++) {
                if (col + row * cols < length) {
                    ciphertext.append(plaintext.charAt(col + row * cols));
                }
            }
        }
        return formatCiphertext(ciphertext.toString());
    }

    private String formatCiphertext(String ciphertext) {
        StringBuilder formatted = new StringBuilder();
        for (int i = 0; i < ciphertext.length(); i++) {
            if (i > 0 && i % cols == 0) {
                formatted.append(" ");
            }
            formatted.append(ciphertext.charAt(i));
        }
        return formatted.toString();
    }
}