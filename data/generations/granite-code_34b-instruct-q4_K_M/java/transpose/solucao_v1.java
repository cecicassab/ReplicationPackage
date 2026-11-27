public class Transpose {
    public String transpose(String toTranspose) {
        String[] lines = toTranspose.split("\n");
        int[] lineLengths = new int[lines.length];
        for (int i = 0; i < lines.length; i++) {
            lineLengths[i] = lines[i].length();
        }
        int maxLineLength = Arrays.stream(lineLengths).max().getAsInt();
        for (int i = 0; i < lines.length; i++) {
            lines[i] = String.format("%1$" + maxLineLength + "s", lines[i]).replace(' ', ' ');
        }
        String[] columns = new String[maxLineLength];
        for (int i = 0; i < maxLineLength; i++) {
            columns[i] = "";
            for (int j = 0; j < lines.length; j++) {
                columns[i] += lines[j].charAt(i);
            }
        }
        String result = "";
        for (String column : columns) {
            result += column + "\n";
        }
        return result.trim();
    }
}