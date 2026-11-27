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
        return transformText(plainText, true);
    }

    public String decode(String cipherText) {
        return transformText(cipherText, false);
    }

    private String generateRandomKey(int length) {
        String characters = "abcdefghijklmnopqrstuvwxyz";
        Random random = new Random();
        StringBuilder key = new StringBuilder();
        for (int i = 0; i < length; i++) {
            key.append(characters.charAt(random.nextInt(characters.length())));
        }
        return key.toString();
    }

    private String transformText(String text, boolean encode) {
        StringBuilder result = new StringBuilder();
        int keyLength = key.length();
        for (int i = 0; i < text.length(); i++) {
            char c = text.charAt(i);
            if (Character.isLetter(c)) {
                char base = Character.isUpperCase(c) ? 'A' : 'a';
                int shift = key.charAt(i % keyLength) - 'a';
                if (!encode) {
                    shift = -shift;
                }
                char transformed = (char) ((c - base + shift + 26) % 26 + base);
                result.append(transformed);
            } else {
                result.append(c);
            }
        }
        return result.toString();
    }
}