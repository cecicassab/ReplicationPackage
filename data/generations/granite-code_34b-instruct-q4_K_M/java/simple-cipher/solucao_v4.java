public class Cipher {
    private String key;

    public Cipher() {
        this.key = generateRandomKey();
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
        String result = "";
        int keyIndex = 0;

        for (char c : text.toCharArray()) {
            if (Character.isLetter(c)) {
                int shift = getShift(c, keyIndex, encode);
                char shiftedChar = getShiftedChar(c, shift, encode);
                result += shiftedChar;
                keyIndex = (keyIndex + 1) % this.key.length();
            } else {
                result += c;
            }
        }

        return result;
    }

    private int getShift(char c, int keyIndex, boolean encode) {
        int shift = this.key.charAt(keyIndex) - 'a';
        if (!encode) {
            shift = -shift;
        }
        return shift;
    }

    private char getShiftedChar(char c, int shift, boolean encode) {
        int charCode = c + shift;
        if (encode && charCode > 'z') {
            charCode -= 26;
        } else if (!encode && charCode < 'a') {
            charCode += 26;
        }
        return (char) charCode;
    }

    private String generateRandomKey() {
        StringBuilder sb = new StringBuilder();
        Random random = new Random();
        for (int i = 0; i < 100; i++) {
            sb.append((char) (random.nextInt(26) + 'a'));
        }
        return sb.toString();
    }
}