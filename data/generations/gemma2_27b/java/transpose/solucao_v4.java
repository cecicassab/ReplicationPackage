public class Transpose {
    public String transpose(String toTranspose) {
        String[] rows = toTranspose.split("\n");
        int maxRowLength = 0;
        for (String row : rows) {
            maxRowLength = Math.max(maxRowLength, row.length());
        }
        StringBuilder transposed = new StringBuilder();
        for (int col = 0; col < maxRowLength; col++) {
            for (String row : rows) {
                if (col < row.length()) {
                    transposed.append(row.charAt(col));
                } else {
                    transposed.append(" ");
                }
            }
            transposed.append("\n");
        }
        return transposed.toString().trim();
    }
}