public class Cipher {
    private String key;

    public Cipher() {
        this.key = generateRandomKey(100);
    }

    public Cipher(String key) {
        this.key = key;
    }

    public String getKey() {
        return this.key;
    }

    public String encode(String plainText) {
        return applyCipher(plainText, true);
    }

    public String decode(String cipherText) {
        return applyCipher(cipherText, false);
    }

    private String applyCipher(String text, boolean encode) {
        StringBuilder result = new StringBuilder();
        int keyIndex = 0;

        for (char c : text.toLowerCase().toCharArray()) {
            if (Character.isLetter(c)) {
                int shift = this.key.charAt(keyIndex) - 'a';
                int newChar = c + (encode ? shift : -shift);

                if (newChar > 'z') {
                    newChar -= 26;
                } else if (newChar < 'a') {
                    newChar += 26;
                }

                result.append((char) newChar);
                keyIndex = (keyIndex + 1) % this.key.length();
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
            result.append((char) (random.nextInt(26) + 'a'));
        }

        return result.toString();
    }
}