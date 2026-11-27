import java.util.ArrayList;
import java.util.List;

class Series {
    private String digits;

    Series(String string) {
        digits = string;
    }

    List<String> slices(int num) {
        List<String> result = new ArrayList<>();
        if (num < 1 || num > digits.length()) {
            return result;
        }
        for (int i = 0; i <= digits.length() - num; i++) {
            result.add(digits.substring(i, i + num));
        }
        return result;
    }
}