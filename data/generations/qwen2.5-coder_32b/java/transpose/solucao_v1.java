public class Transpose {
    public String transpose(String toTranspose) {
        String[] lines = toTranspose.split("\n");
        int maxLength = 0;
        for (String line : lines) {
            maxLength = Math.max(maxLength, line.length());
        }

        StringBuilder[] transposedLines = new StringBuilder[maxLength];
        for (int i = 0; i < maxLength; i++) {
            transposedLines[i] = new StringBuilder();
        }

        for (String line : lines) {
            for (int i = 0; i < maxLength; i++) {
                if (i < line.length()) {
                    transposedLines[i].append(line.charAt(i));
                } else {
                    transposedLines[i].append(' ');
                }
            }
        }

        StringBuilder result = new StringBuilder();
        for (int i = 0; i < maxLength; i++) {
            result.append(transposedLines[i].toString().stripTrailing());
            if (i < maxLength - 1) {
                result.append("\n");
            }
        }

        return result.toString();
    }
}