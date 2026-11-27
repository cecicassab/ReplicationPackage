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
        StringBuilder encodedText = new StringBuilder();
        for (int i = 0; i < plainText.length(); i++) {
            char c = plainText.charAt(i);
            if (Character.isLetter(c)) {
                char base = Character.isUpperCase(c) ? 'A' : 'a';
                int shift = key.charAt(i % key.length()) - 'a';
                encodedText.append((char) ((c - base + shift) % 26 + base));
            } else {
                encodedText.append(c);
            }
        }
        return encodedText.toString();
    }

    public String decode(String cipherText) {
        StringBuilder decodedText = new StringBuilder();
        for (int i = 0; i < cipherText.length(); i++) {
            char c = cipherText.charAt(i);
            if (Character.isLetter(c)) {
                char base = Character.isUpperCase(c) ? 'A' : 'a';
                int shift = key.charAt(i % key.length()) - 'a';
                decodedText.append((char) ((c - base - shift + 26) % 26 + base));
            } else {
                decodedText.append(c);
            }
        }
        return decodedText.toString();
    }

    private String generateRandomKey(int length) {
        Random random = new Random();
        StringBuilder key = new StringBuilder();
        for (int i = 0; i < length; i++) {
            key.append((char) ('a' + random.nextInt(26)));
        }
        return key.toString();
    }
}