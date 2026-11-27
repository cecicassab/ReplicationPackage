import java.util.ArrayList;
import java.util.List;

class DiamondPrinter {

    List<String> printToList(char a) {
        List<String> diamond = new ArrayList<>();
        int size = a - 'A' + 1;
        for (int i = 0; i < size; i++) {
            diamond.add(buildLine(a, i, size));
        }
        for (int i = size - 2; i >= 0; i--) {
            diamond.add(buildLine(a, i, size));
        }
        return diamond;
    }

    private String buildLine(char a, int i, int size) {
        int leftRightSpaces = size - i - 1;
        int middleSpaces = i * 2;
        char leftRightChar = (char) (a - leftRightSpaces);
        char middleChar = (char) (a - i);
        return String.format("%" + leftRightSpaces + "s%" + middleSpaces + "c%" + leftRightSpaces + "s",
                leftRightChar, middleChar, leftRightChar);
    }

}