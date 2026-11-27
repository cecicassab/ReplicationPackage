public class Transpose {
    public String transpose(String toTranspose) {
        String[] lines = toTranspose.split("\n");
        int[] lengths = new int[lines.length];
        for (int i = 0; i < lines.length; i++) {
            lengths[i] = lines[i].length();
        }
        int width = 0;
        for (int length : lengths) {
            width = Math.max(width, length);
        }
        char[][] characters = new char[width][lines.length];
        for (int i = 0; i < width; i++) {
            for (int j = 0; j < lines.length; j++) {
                if (i < lengths[j]) {
                    characters[i][j] = lines[j].charAt(i);
                } else {
                    characters[i][j] = ' ';
                }
            }
        }
        StringBuilder builder = new StringBuilder();
        for (int i = 0; i < lines.length; i++) {
            for (int j = 0; j < width; j++) {
                builder.append(characters[j][i]);
            }
            builder.append("\n");
        }
        return builder.toString();
    }
}