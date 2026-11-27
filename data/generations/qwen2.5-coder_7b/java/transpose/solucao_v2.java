public class Transpose {
    public String transpose(String toTranspose) {
        String[] lines = toTranspose.split("\n");
        int maxLength = 0;
        for (String line : lines) {
            maxLength = Math.max(maxLength, line.length());
        }
        
        StringBuilder[] transposedLines = new StringBuilder[maxLength];
        for (int i = 0; i < maxLength; i++) {
            transposedLines[i] = new StringBuilder();
        }
        
        for (String line : lines) {
            for (int i = 0; i < line.length(); i++) {
                transposedLines[i].append(line.charAt(i));
            }
            for (int i = line.length(); i < maxLength; i++) {
                transposedLines[i].append(' ');
            }
        }
        
        return String.join("\n", transposedLines);
    }
}