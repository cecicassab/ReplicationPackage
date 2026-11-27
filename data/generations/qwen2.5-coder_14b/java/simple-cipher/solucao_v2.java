import java.util.Random;

public class Cipher {
    private String key;

    public Cipher() {
        this(generateRandomKey(100));
    }

    public Cipher(String key) {
        if (key == null || key.isEmpty() || !key.matches("[a-z]+")) {
            throw new IllegalArgumentException("Key must be a non-empty string of lowercase letters.");
        }
        this.key = key;
    }

    public String getKey() {
        return key;
    }

    public String encode(String plainText) {
        return transform(plainText, true);
    }

    public String decode(String cipherText) {
        return transform(cipherText, false);
    }

    private String transform(String text, boolean encode) {
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < text.length(); i++) {
            char ch = text.charAt(i);
            if (Character.isLetter(ch)) {
                int shift = key.charAt(i % key.length()) - 'a';
                if (!encode) {
                    shift = -shift;
                }
                char shifted = (char) (ch + shift);
                if (Character.isLowerCase(ch)) {
                    if (shifted < 'a') {
                        shifted += 26;
                    } else if (shifted > 'z') {
                        shifted -= 26;
                    }
                }
                result.append(shifted);
            } else {
                result.append(ch);
            }
        }
        return result.toString();
    }

    private String generateRandomKey(int length) {
        Random random = new Random();
        StringBuilder key = new StringBuilder(length);
        for (int i = 0; i < length; i++) {
            key.append((char) ('a' + random.nextInt(26)));
        }
        return key.toString();
    }
}