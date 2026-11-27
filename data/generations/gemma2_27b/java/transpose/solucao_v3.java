public class Transpose {
    public String transpose(String toTranspose) {
        String[] lines = toTranspose.split("\n");
        int maxLength = 0;
        for (String line : lines) {
            maxLength = Math.max(maxLength, line.length());
        }
        StringBuilder transposed = new StringBuilder();
        for (int i = 0; i < maxLength; i++) {
            for (String line : lines) {
                if (i < line.length()) {
                    transposed.append(line.charAt(i));
                } else {
                    transposed.append(" ");
                }
            }
            transposed.append("\n");
        }
        return transposed.toString().trim();
    }
}