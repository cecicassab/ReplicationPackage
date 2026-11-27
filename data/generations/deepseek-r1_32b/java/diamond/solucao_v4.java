import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        int k = a - 'A' + 1;
        int size = 2 * k - 1;
        List<String> result = new java.util.ArrayList<>();

        for (int i = 0; i < size; i++) {
            int distance = Math.abs(i - (k - 1));
            int level = k - distance;
            char letter = (char) ('A' + (level - 1));

            int left = (k - 1) - (level - 1);
            int right = (k - 1) + (level - 1);

            char[] row = new char[size];
            for (int j = 0; j < size; j++) {
                row[j] = ' ';
            }

            if (left == right) {
                row[left] = letter;
            } else {
                row[left] = letter;
                row[right] = letter;
            }

            result.add(new String(row));
        }

        return result;
    }
}