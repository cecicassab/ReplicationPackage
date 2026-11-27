import java.util.ArrayList;
import java.util.List;

class Series {
    private String string;

    Series(String string) {
        this.string = string;
    }

    List<String> slices(int num) {
        List<String> result = new ArrayList<>();
        if (num <= 0 || num > string.length()) {
            return result;
        }
        for (int i = 0; i <= string.length() - num; i++) {
            result.add(string.substring(i, i + num));
        }
        return result;
    }
}