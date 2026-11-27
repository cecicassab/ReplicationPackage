class CryptoSquare {

    private String ciphertext;

    CryptoSquare(String plaintext) {
        String normalizedText = plaintext.replaceAll("[^a-zA-Z0-9]", "").toLowerCase();
        int length = normalizedText.length();
        int c = (int) Math.ceil(Math.sqrt(length));
        int r = (int) Math.ceil((double) length / c);

        char[][] grid = new char[r][c];
        for (int i = 0; i < length; i++) {
            grid[i / c][i % c] = normalizedText.charAt(i);
        }

        StringBuilder encoded = new StringBuilder();
        for (int col = 0; col < c; col++) {
            for (int row = 0; row < r; row++) {
                if (col < grid[row].length) {
                    encoded.append(grid[row][col]);
                }
            }
            if (col < c - 1) {
                encoded.append(" ");
            }
        }

        this.ciphertext = encoded.toString();
    }

    String getCiphertext() {
        return ciphertext;
    }

}