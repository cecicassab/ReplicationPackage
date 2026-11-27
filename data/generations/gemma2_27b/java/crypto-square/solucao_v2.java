class CryptoSquare {

    private String plaintext;
    private int rows;
    private int cols;

    CryptoSquare(String plaintext) {
        this.plaintext = plaintext.replaceAll("[^a-zA-Z]", "").toLowerCase();
        int len = this.plaintext.length();
        this.cols = (int) Math.ceil(Math.sqrt(len));
        this.rows = (int) Math.ceil((double) len / this.cols);
    }

    String getCiphertext() {
        char[][] matrix = new char[rows][cols];
        int index = 0;
        for (int i = 0; i < rows; i++) {
            for (int j = 0; j < cols; j++) {
                if (index < plaintext.length()) {
                    matrix[i][j] = plaintext.charAt(index++);
                } else {
                    matrix[i][j] = ' ';
                }
            }
        }
        StringBuilder ciphertext = new StringBuilder();
        for (int j = 0; j < cols; j++) {
            for (int i = 0; i < rows; i++) {
                ciphertext.append(matrix[i][j]);
            }
            ciphertext.append(" ");
        }
        return ciphertext.toString().trim();
    }

}