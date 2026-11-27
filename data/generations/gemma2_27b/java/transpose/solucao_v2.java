public class Transpose {
    public String transpose(String toTranspose) {
        String[] lines = toTranspose.split("\n");
        int maxLen = 0;
        for (String line : lines) {
            maxLen = Math.max(maxLen, line.length());
        }
        StringBuilder[] transposedLines = new StringBuilder[maxLen];
        for (int i = 0; i < maxLen; i++) {
            transposedLines[i] = new StringBuilder();
        }
        for (String line : lines) {
            for (int i = 0; i < line.length(); i++) {
                transposedLines[i].append(line.charAt(i));
            }
            for (int i = line.length(); i < maxLen; i++) {
                transposedLines[i].append(" ");
            }
        }
        StringBuilder result = new StringBuilder();
        for (StringBuilder sb : transposedLines) {
            result.append(sb.toString()).append("\n");
        }
        return result.toString().trim();
    }
}