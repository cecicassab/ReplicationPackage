public class Transpose {
    public String transpose(String toTranspose) {
        String[] rows = toTranspose.split("\n");
        int maxLen = 0;
        for (String row : rows) {
            maxLen = Math.max(maxLen, row.length());
        }
        StringBuilder transposed = new StringBuilder();
        for (int col = 0; col < maxLen; col++) {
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