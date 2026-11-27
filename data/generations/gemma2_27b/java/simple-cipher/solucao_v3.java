import java.util.Random;

public class Cipher {
    private String key;

    public Cipher() {
        Random random = new Random();
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 100; i++) {
            sb.append((char) ('a' + random.nextInt(26)));
        }
        this.key = sb.toString();
    }

    public Cipher(String key) {
        this.key = key.toLowerCase();
    }

    public String getKey() {
        return key;
    }

    public String encode(String plainText) {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < plainText.length(); i++) {
            char c = plainText.charAt(i);
            if (Character.isLetter(c)) {
                int shift = key.charAt(i % key.length()) - 'a';
                if (Character.isLowerCase(c)) {
                    sb.append((char) (((c - 'a' + shift) % 26) + 'a'));
                } else {
                    sb.append((char) (((c - 'A' + shift) % 26) + 'A'));
                }
            } else {
                sb.append(c);
            }
        }
        return sb.toString();
    }

    public String decode(String cipherText) {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < cipherText.length(); i++) {
            char c = cipherText.charAt(i);
            if (Character.isLetter(c)) {
                int shift = key.charAt(i % key.length()) - 'a';
                if (Character.isLowerCase(c)) {
                    sb.append((char) (((c - 'a' - shift + 26) % 26) + 'a'));
                } else {
                    sb.append((char) (((c - 'A' - shift + 26) % 26) + 'A'));
                }
            } else {
                sb.append(c);
            }
        }
        return sb.toString();
    }
}