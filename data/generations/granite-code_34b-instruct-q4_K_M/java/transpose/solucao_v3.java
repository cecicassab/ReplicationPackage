public class Transpose {
    public String transpose(String toTranspose) {
        if (toTranspose == null || toTranspose.isEmpty()) {
            return "";
        }

        String[] lines = toTranspose.split("\n");
        int[] rowLengths = new int[lines.length];
        for (int i = 0; i < lines.length; i++) {
            rowLengths[i] = lines[i].length();
        }

        int maxRowLength = 0;
        for (int rowLength : rowLengths) {
            if (rowLength > maxRowLength) {
                maxRowLength = rowLength;
            }
        }

        StringBuilder transposed = new StringBuilder();
        for (int i = 0; i < maxRowLength; i++) {
            for (int j = 0; j < lines.length; j++) {
                if (i < rowLengths[j]) {
                    transposed.append(lines[j].charAt(i));
                } else {
                    transposed.append(" ");
                }
            }
            transposed.append("\n");
        }

        return transposed.toString().trim();
    }
}