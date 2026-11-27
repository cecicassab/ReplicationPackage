class CryptoSquare {

    CryptoSquare(String plaintext) {
        this.ciphertext = ciphertext(plaintext);
    }

    String getCiphertext() {
        return ciphertext;
    }

    private String ciphertext(String message) {
        String cleanMessage = message.replaceAll("[^a-z0-9]", "").toLowerCase();
        int messageLength = cleanMessage.length();
        int columns = (int) Math.ceil(Math.sqrt(messageLength));
        int rows = (int) Math.ceil((double) messageLength / columns);
        StringBuilder ciphertext = new StringBuilder();
        for (int i = 0; i < columns; i++) {
            for (int j = 0; j < rows; j++) {
                int index = i + j * columns;
                if (index < messageLength) {
                    ciphertext.append(cleanMessage.charAt(index));
                }
            }
            ciphertext.append(" ");
        }
        return ciphertext.toString().trim();
    }

    private final String ciphertext;

}