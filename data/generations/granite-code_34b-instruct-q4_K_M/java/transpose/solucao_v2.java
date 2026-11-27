public class Transpose {
    public String transpose(String toTranspose) {
        String[] lines = toTranspose.split("\n");
        int width = lines.length > 0 ? lines[0].length() : 0;
        for (String line : lines) {
            width = Math.max(width, line.length());
        }
        char[][] matrix = new char[lines.length][width];
        for (int i = 0; i < lines.length; i++) {
            String line = lines[i];
            for (int j = 0; j < line.length(); j++) {
                matrix[i][j] = line.charAt(j);
            }
        }
        StringBuilder result = new StringBuilder();
        for (int j = 0; j < width; j++) {
            for (int i = 0; i < lines.length; i++) {
                if (i < matrix.length) {
                    result.append(matrix[i][j]);
                }
            }
            result.append("\n");
        }
        return result.toString();
    }
}