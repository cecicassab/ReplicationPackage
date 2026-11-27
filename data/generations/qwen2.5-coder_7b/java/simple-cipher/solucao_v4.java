import java.util.Random;

public class Cipher {
    private String key;

    public Cipher() {
        this.key = generateRandomKey(100);
    }

    public Cipher(String key) {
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

    private String transform(String text, boolean isEncoding) {
        StringBuilder result = new StringBuilder();
        int keyIndex = 0;
        for (char c : text.toCharArray()) {
            if (Character.isLetter(c)) {
                char base = Character.isUpperCase(c) ? 'A' : 'a';
                int shift = key.charAt(keyIndex) - 'a';
                if (!isEncoding) {
                    shift = -shift;
                }
                char transformed = (char) ((c - base + shift + 26) % 26 + base);
                result.append(transformed);
                keyIndex = (keyIndex + 1) % key.length();
            } else {
                result.append(c);
            }
        }
        return result.toString();
    }

    private String generateRandomKey(int length) {
        Random random = new Random();
        StringBuilder key = new StringBuilder();
        for (int i = 0; i < length; i++) {
            key.append((char) (random.nextInt(26) + 'a'));
        }
        return key.toString();
    }
}