class CryptoSquare {

    CryptoSquare(String plaintext) {
        this.ciphertext = ciphertext(plaintext);
    }

    String getCiphertext() {
        return ciphertext;
    }

    private String ciphertext(String text) {
        String normalized = text.replaceAll("[^a-z0-9]", "").toLowerCase();
        int size = (int) Math.ceil(Math.sqrt(normalized.length()));
        StringBuilder ciphertext = new StringBuilder();
        for (int i = 0; i < size; i++) {
            for (int j = 0; j < size; j++) {
                int index = i + j * size;
                if (index < normalized.length()) {
                    ciphertext.append(normalized.charAt(index));
                }
            }
            ciphertext.append(" ");
        }
        return ciphertext.toString().trim();
    }

    private String ciphertext;

}