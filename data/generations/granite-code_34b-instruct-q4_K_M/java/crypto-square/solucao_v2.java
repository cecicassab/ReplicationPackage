class CryptoSquare {

    CryptoSquare(String plaintext) {
        this.ciphertext = ciphertext(plaintext);
    }

    String getCiphertext() {
        return this.ciphertext;
    }

    private String ciphertext(String text) {
        String normalized = text.replaceAll("\\W", "").toLowerCase();
        int size = (int) Math.ceil(Math.sqrt(normalized.length()));
        StringBuilder ciphertext = new StringBuilder();
        for (int row = 0; row < size; row++) {
            for (int column = 0; column < size; column++) {
                int index = row + column * size;
                if (index < normalized.length()) {
                    ciphertext.append(normalized.charAt(index));
                }
            }
            ciphertext.append(' ');
        }
        return ciphertext.toString().trim();
    }

    private String ciphertext;
}