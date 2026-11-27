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

        for (char c : text.toCharArray()) {
            if (Character.isLetter(c)) {
                char keyLetter = this.key.charAt(keyIndex);
                int shift = Character.getNumericValue(keyLetter) - Character.getNumericValue('a');
                char shiftedChar = (char) (c + (encode ? shift : -shift));

                if (Character.isUpperCase(c)) {
                    result.append(Character.toUpperCase(shiftedChar));
                } else {
                    result.append(Character.toLowerCase(shiftedChar));
                }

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