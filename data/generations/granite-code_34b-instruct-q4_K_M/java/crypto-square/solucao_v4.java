class CryptoSquare {

    CryptoSquare(String plaintext) {
        if (plaintext == null || plaintext.isEmpty()) {
            throw new IllegalArgumentException("Input cannot be null or empty");
        }
        this.plaintext = plaintext.replaceAll("[^a-zA-Z0-9]", "").toLowerCase();
    }

    String getCiphertext() {
        int size = (int) Math.ceil(Math.sqrt(this.plaintext.length()));
        StringBuilder ciphertext = new StringBuilder();
        for (int i = 0; i < size; i++) {
            for (int j = i; j < this.plaintext.length(); j += size) {
                ciphertext.append(this.plaintext.charAt(j));
            }
            ciphertext.append(" ");
        }
        return ciphertext.toString().trim();
    }

}