import java.util.ArrayList;
import java.util.List;

class Series {
    private String string;

    Series(String string) {
        this.string = string;
    }

    List<String> slices(int num) {
        List<String> result = new ArrayList<>();
        if (num > string.length()) {
            throw new IllegalArgumentException("Slice size is larger than the series length.");
        }
        for (int i = 0; i <= string.length() - num; i++) {
            result.add(string.substring(i, i + num));
        }
        return result;
    }
}