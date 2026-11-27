class CryptoSquare {

    CryptoSquare(String plaintext) {
        this.plaintext = plaintext.replaceAll("[^a-z0-9]", "").toLowerCase();
    }

    String getCiphertext() {
        int columns = (int) Math.ceil(Math.sqrt(this.plaintext.length()));
        int rows = (int) Math.ceil((double) this.plaintext.length() / columns);
        StringBuilder ciphertext = new StringBuilder();

        for (int i = 0; i < columns; i++) {
            for (int j = 0; j < rows; j++) {
                int index = i + j * columns;
                if (index < this.plaintext.length()) {
                    ciphertext.append(this.plaintext.charAt(index));
                }
            }
            ciphertext.append(" ");
        }

        return ciphertext.toString().trim();
    }

    private final String plaintext;

}