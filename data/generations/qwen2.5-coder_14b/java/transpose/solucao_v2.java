public class Transpose {
    public String transpose(String toTranspose) {
        if (toTranspose == null || toTranspose.isEmpty()) {
            return "";
        }

        String[] lines = toTranspose.split("\n");
        int maxLength = 0;

        // Find the maximum line length
        for (String line : lines) {
            maxLength = Math.max(maxLength, line.length());
        }

        // Initialize the result with spaces
        StringBuilder[] transposed = new StringBuilder[maxLength];
        for (int i = 0; i < maxLength; i++) {
            transposed[i] = new StringBuilder();
            for (int j = 0; j < lines.length; j++) {
                if (i < lines[j].length()) {
                    transposed[i].append(lines[j].charAt(i));
                } else {
                    transposed[i].append(' ');
                }
            }
        }

        // Build the final transposed string
        StringBuilder result = new StringBuilder();
        for (StringBuilder line : transposed) {
            result.append(line.toString().stripTrailing()).append("\n");
        }

        // Remove the trailing newline
        return result.toString().stripTrailing();
    }
}