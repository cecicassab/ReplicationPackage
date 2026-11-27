public class Cipher {
    private String key;

    public Cipher() {
        this("");
    }

    public Cipher(String key) {
        if (key == null) {
            key = "";
        }
        StringBuilder sb = new StringBuilder();
        for (char c : key.toCharArray()) {
            if (Character.isLetter(c)) {
                sb.append(Character.toLowerCase(c));
            }
        }
        String processedKey = sb.toString();
        if (processedKey.isEmpty()) {
            this.key = generateRandomKey();
        } else {
            this.key = processedKey;
        }
    }

    private String generateRandomKey() {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < 100; i++) {
            char c = (char) ('a' + (Math.random() * 26));
            sb.append(c);
        }
        return sb.toString();
    }

    public String getKey() {
        return key;
    }

    public String encode(String plainText) {
        if (plainText == null) {
            return "";
        }
        StringBuilder result = new StringBuilder();
        int keyLength = key.length();
        for (int i = 0; i < plainText.length(); i++) {
            char c = plainText.charAt(i);
            if (Character.isLowerCase(c)) {
                int shift = key.charAt(i % keyLength) - 'a';
                int shifted = (c - 'a' + shift) % 26;
                result.append((char) ('a' + shifted));
            } else {
                result.append(c);
            }
        }
        return result.toString();
    }

    public String decode(String cipherText) {
        if (cipherText == null) {
            return "";
        }
        StringBuilder result = new StringBuilder();
        int keyLength = key.length();
        for (int i = 0; i < cipherText.length(); i++) {
            char c = cipherText.charAt(i);
            if (Character.isLowerCase(c)) {
                int shift = key.charAt(i % keyLength) - 'a';
                int shifted = (c - 'a' - shift + 26) % 26;
                result.append((char) ('a' + shifted));
            } else {
                result.append(c);
            }
        }
        return result.toString();
    }
}