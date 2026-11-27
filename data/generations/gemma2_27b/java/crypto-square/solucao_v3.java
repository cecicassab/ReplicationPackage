class CryptoSquare {

    private String plaintext;
    private int rows;
    private int cols;

    CryptoSquare(String plaintext) {
        this.plaintext = plaintext.replaceAll("[^a-zA-Z0-9]", "").toLowerCase();
        int len = this.plaintext.length();
        this.cols = (int) Math.ceil(Math.sqrt(len));
        this.rows = (int) Math.ceil((double) len / this.cols);
    }

    String getCiphertext() {
        StringBuilder sb = new StringBuilder();
        for (int col = 0; col < cols; col++) {
            for (int row = 0; row < rows; row++) {
                int index = row * cols + col;
                if (index < plaintext.length()) {
                    sb.append(plaintext.charAt(index));
                }
            }
            sb.append(" ");
        }
        return sb.toString().trim();
    }

}