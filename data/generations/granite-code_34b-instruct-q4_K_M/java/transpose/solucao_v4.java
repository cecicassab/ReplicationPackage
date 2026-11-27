public class Transpose {
    public String transpose(String toTranspose) {
        String[] rows = toTranspose.split("\n");
        int[] rowLengths = new int[rows.length];
        for (int i = 0; i < rows.length; i++) {
            rowLengths[i] = rows[i].length();
        }
        int columns = Arrays.stream(rowLengths).max().getAsInt();
        StringBuilder result = new StringBuilder();
        for (int i = 0; i < columns; i++) {
            for (int j = 0; j < rows.length; j++) {
                if (i < rowLengths[j]) {
                    result.append(rows[j].charAt(i));
                } else {
                    result.append(" ");
                }
            }
            result.append("\n");
        }
        return result.toString().trim();
    }
}