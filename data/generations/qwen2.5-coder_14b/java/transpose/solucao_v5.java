public class Transpose {
    public String transpose(String toTranspose) {
        if (toTranspose == null || toTranspose.isEmpty()) {
            return "";
        }

        String[] lines = toTranspose.split("\n");
        int maxLength = 0;

        // Find the maximum length of the rows
        for (String line : lines) {
            maxLength = Math.max(maxLength, line.length());
        }

        StringBuilder[] transposed = new StringBuilder[maxLength];
        for (int i = 0; i < maxLength; i++) {
            transposed[i] = new StringBuilder();
        }

        // Transpose the matrix
        for (String line : lines) {
            for (int i = 0; i < maxLength; i++) {
                if (i < line.length()) {
                    transposed[i].append(line.charAt(i));
                } else {
                    transposed[i].append(' ');
                }
            }
        }

        // Build the result string
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < maxLength; i++) {
            if (i > 0) {
                result.append("\n");
            }
            result.append(transposed[i].toString());
        }

        return result.toString();
    }
}