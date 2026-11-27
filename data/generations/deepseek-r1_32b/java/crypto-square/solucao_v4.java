import java.util.Collections;
import java.util.ArrayList;

public class CryptoSquare {
    private String ciphertext;

    public CryptoSquare(String plaintext) {
        String normalized = plaintext.replaceAll("[^a-zA-Z]", "").toLowerCase();
        int L = normalized.length();

        if (L == 0) {
            ciphertext = "";
            return;
        }

        int r = (int) Math.sqrt(L);
        int c;

        if (r * r >= L) {
            c = r;
        } else if ((r + 1) * r >= L) {
            c = r + 1;
        } else {
            r += 1;
            c = r;
        }

        int total = r * c;
        if (normalized.length() < total) {
            normalized += String.join("", Collections.nCopies(total - normalized.length(), " "));
        }

        char[][] grid = new char[r][c];
        int index = 0;
        for (int row = 0; row < r; row++) {
            for (int col = 0; col < c; col++) {
                if (index < normalized.length()) {
                    grid[row][col] = normalized.charAt(index);
                } else {
                    grid[row][col] = ' ';
                }
                index++;
            }
        }

        StringBuilder ciphertextSb = new StringBuilder();
        for (int col = 0; col < c; col++) {
            for (int row = 0; row < r; row++) {
                ciphertextSb.append(grid[row][col]);
            }
        }

        String ciphertextStr = ciphertextSb.toString();
        ArrayList<String> chunks = new ArrayList<>();
        for (int i = 0; i < c; i++) {
            int start = i * r;
            int end = start + r;
            String chunk = ciphertextStr.substring(start, end);
            chunks.add(chunk);
        }

        ciphertext = String.join(" ", chunks);
    }

    public String getCiphertext() {
        return ciphertext;
    }
}