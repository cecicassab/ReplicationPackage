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
        return applyShift(plainText, true);
    }

    public String decode(String cipherText) {
        return applyShift(cipherText, false);
    }

    private String applyShift(String text, boolean encode) {
        StringBuilder result = new StringBuilder();

        for (int i = 0; i < text.length(); i++) {
            char c = text.charAt(i);

            if (Character.isLetter(c)) {
                int keyIndex = i % this.key.length();
                int shift = this.key.charAt(keyIndex) - 'a';
                int newChar = c + (encode ? shift : -shift);

                if (Character.isUpperCase(c)) {
                    newChar = Math.floorMod(newChar - 'A', 26) + 'A';
                } else {
                    newChar = Math.floorMod(newChar - 'a', 26) + 'a';
                }

                result.append((char) newChar);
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