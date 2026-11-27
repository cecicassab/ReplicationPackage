public class Transpose {
    public String transpose(String toTranspose) {
        String[] rows = toTranspose.split("\n");
        if (rows.length == 0) {
            return "";
        }
        int maxLen = 0;
        for (String row : rows) {
            maxLen = Math.max(maxLen, row.length());
        }
        for (int i = 0; i < rows.length; i++) {
            String row = rows[i];
            int pad = maxLen - row.length();
            if (pad > 0) {
                StringBuilder sb = new StringBuilder();
                for (int j = 0; j < pad; j++) {
                    sb.append(' ');
                }
                row += sb.toString();
                rows[i] = row;
            }
        }
        StringBuilder transposed = new StringBuilder();
        for (int col = 0; col < maxLen; col++) {
            for (int row = 0; row < rows.length; row++) {
                transposed.append(rows[row].charAt(col));
            }
            if (col != maxLen - 1) {
                transposed.append('\n');
            }
        }
        return transposed.toString();
    }
}