public class Cipher {
    private String key;

    public Cipher() {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 100; i++) {
            char c = (char) ('a' + (Math.random() * 26));
            sb.append(c);
        }
        this.key = sb.toString();
    }

    public Cipher(String key) {
        this.key = key;
    }

    public String getKey() {
        return this.key;
    }

    public String encode(String plainText) {
        StringBuilder result = new StringBuilder();
        int keyLength = key.length();
        for (int i = 0; i < plainText.length(); i++) {
            char c = plainText.charAt(i);
            if (Character.isLowerCase(c)) {
                int shiftIndex = i % keyLength;
                char keyChar = key.charAt(shiftIndex);
                int shift = keyChar - 'a';
                int shifted = (c - 'a' + shift) % 26;
                shifted += 'a';
                result.append((char) shifted);
            } else {
                result.append(c);
            }
        }
        return result.toString();
    }

    public String decode(String cipherText) {
        StringBuilder result = new StringBuilder();
        int keyLength = key.length();
        for (int i = 0; i < cipherText.length(); i++) {
            char c = cipherText.charAt(i);
            if (Character.isLowerCase(c)) {
                int shiftIndex = i % keyLength;
                char keyChar = key.charAt(shiftIndex);
                int shift = keyChar - 'a';
                int shifted = (c - 'a' - shift + 26) % 26;
                shifted += 'a';
                result.append((char) shifted);
            } else {
                result.append(c);
            }
        }
        return result.toString();
    }
}