public class Cipher {
    private String key;

    public Cipher() {
        key = generateRandomKey(100);
    }

    public Cipher(String key) {
        this.key = key;
    }

    public String getKey() {
        return key;
    }

    public String encode(String plainText) {
        return applyShift(plainText, true);
    }

    public String decode(String cipherText) {
        return applyShift(cipherText, false);
    }

    private String applyShift(String text, boolean encode) {
        StringBuilder result = new StringBuilder();
        int keyIndex = 0;

        for (char c : text.toCharArray()) {
            if (Character.isLetter(c)) {
                int shift = key.charAt(keyIndex) - 'a';
                char shifted = (char) ('a' + ((c - 'a' + (encode ? shift : -shift)) % 26));
                result.append(shifted);
                keyIndex = (keyIndex + 1) % key.length();
            } else {
                result.append(c);
            }
        }

        return result.toString();
    }

    private String generateRandomKey(int length) {
        StringBuilder result = new StringBuilder();
        Random random = new Random();

        for (int i = 0; i < length; i++) {
            result.append((char) ('a' + random.nextInt(26)));
        }

        return result.toString();
    }
}