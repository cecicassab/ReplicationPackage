class CryptoSquare {

    private String normalizedText;
    private int rows;
    private int cols;

    CryptoSquare(String plaintext) {
        this.normalizedText = plaintext.replaceAll("[^a-zA-Z]", "").toLowerCase();
        int length = this.normalizedText.length();
        int r = (int) Math.floor(Math.sqrt(length));
        int c = (int) Math.ceil(Math.sqrt(length));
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
        StringBuilder ciphertext = new StringBuilder();
        for (int col = 0; col < cols; col++) {
            for (int row = 0; row < rows; row++) {
                int index = row * cols + col;
                if (index < normalizedText.length()) {
                    ciphertext.append(normalizedText.charAt(index));
                } else {
                    ciphertext.append(" ");
                }
            }
            if (col < cols - 1) {
                ciphertext.append(" ");
            }
        }
        return ciphertext.toString();
    }

}