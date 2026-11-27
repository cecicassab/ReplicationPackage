import java.security.SecureRandom;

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
        return vigenereCipher(plainText, true);
    }

    public String decode(String cipherText) {
        return vigenereCipher(cipherText, false);
    }

    private String vigenereCipher(String text, boolean encode) {
        StringBuilder result = new StringBuilder();
        int keyLength = key.length();
        for (int i = 0; i < text.length(); i++) {
            char textChar = text.charAt(i);
            if (Character.isLowerCase(textChar)) {
                int shift = key.charAt(i % keyLength) - 'a';
                if (!encode) {
                    shift = 26 - shift;
                }
                char shiftedChar = (char) ((textChar - 'a' + shift) % 26 + 'a');
                result.append(shiftedChar);
            } else {
                result.append(textChar);
            }
        }
        return result.toString();
    }

    private String generateRandomKey(int length) {
        SecureRandom random = new SecureRandom();
        StringBuilder key = new StringBuilder(length);
        for (int i = 0; i < length; i++) {
            key.append((char) ('a' + random.nextInt(26)));
        }
        return key.toString();
    }
}