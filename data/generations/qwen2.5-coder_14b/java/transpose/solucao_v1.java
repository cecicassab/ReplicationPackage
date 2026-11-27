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

        StringBuilder transposed = new StringBuilder();

        // Transpose the matrix
        for (int i = 0; i < maxLength; i++) {
            for (int j = 0; j < lines.length; j++) {
                if (i < lines[j].length()) {
                    transposed.append(lines[j].charAt(i));
                } else {
                    transposed.append(' ');
                }
            }
            if (i < maxLength - 1) {
                transposed.append("\n");
            }
        }

        return transposed.toString();
    }
}