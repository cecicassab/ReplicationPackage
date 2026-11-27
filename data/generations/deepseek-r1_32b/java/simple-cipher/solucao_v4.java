import java.util.Random;

public class Cipher {
    private String key;

    public Cipher() {
        Random random = new Random();
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 100; i++) {
            char c = (char) (random.nextInt(26) + 'a');
            sb.append(c);
        }
        this.key = sb.toString();
    }

    public Cipher(String key) {
        this.key = key;
    }

    public String getKey() {
        return key;
    }

    public String encode(String plainText) {
        if (plainText == null) {
            return null;
        }
        int keyLength = key.length();
        if (keyLength == 0) {
            return plainText;
        }
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < plainText.length(); i++) {
            char c = plainText.charAt(i);
            if (c >= 'a' && c <= 'z') {
                int keyIndex = i % keyLength;
                char keyChar = key.charAt(keyIndex);
                int shift = keyChar - 'a';
                int shifted = (c - 'a' + shift) % 26;
                if (shifted < 0) {
                    shifted += 26;
                }
                result.append((char) (shifted + 'a'));
            } else {
                result.append(c);
            }
        }
        return result.toString();
    }

    public String decode(String cipherText) {
        if (cipherText == null) {
            return null;
        }
        int keyLength = key.length();
        if (keyLength == 0) {
            return cipherText;
        }
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < cipherText.length(); i++) {
            char c = cipherText.charAt(i);
            if (c >= 'a' && c <= 'z') {
                int keyIndex = i % keyLength;
                char keyChar = key.charAt(keyIndex);
                int shift = keyChar - 'a';
                int shifted = (c - 'a' - shift + 26) % 26;
                result.append((char) (shifted + 'a'));
            } else {
                result.append(c);
            }
        }
        return result.toString();
    }
}