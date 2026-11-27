import java.util.ArrayList;
import java.util.List;

class Series {
    private String numberString;

    Series(String string) {
        this.numberString = string;
    }

    List<String> slices(int num) {
        List<String> result = new ArrayList<>();
        if (num > numberString.length() || num <= 0) {
            return result;
        }
        for (int i = 0; i <= numberString.length() - num; i++) {
            result.add(numberString.substring(i, i + num));
        }
        return result;
    }
}