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
        this.cols = (int) Math.ceil(Math.sqrt(length));
        this.rows = (int) Math.ceil((double) length / cols);
    }

    private String normalize(String text) {
        return text.replaceAll("[^a-zA-Z0-9]", "").toLowerCase();
    }

    String getCiphertext() {
        StringBuilder ciphertext = new StringBuilder();
        for (int i = 0; i < cols; i++) {
            for (int j = 0; j < rows; j++) {
                if (i + j * cols < length) {
                    ciphertext.append(plaintext.charAt(i + j * cols));
                }
            }
            if (i < cols - 1) {
                ciphertext.append(" ");
            }
        }
        return ciphertext.toString();
    }
}