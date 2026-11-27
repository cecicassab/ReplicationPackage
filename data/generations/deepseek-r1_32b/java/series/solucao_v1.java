import java.util.ArrayList;
import java.util.List;

class Series {
    private String string;

    Series(String string) {
        this.string = string;
    }

    List<String> slices(int num) {
        List<String> result = new ArrayList<>();
        int length = string.length();
        if (num <= 0 || num > length) {
            return result;
        }
        for (int i = 0; i <= length - num; i++) {
            String substring = string.substring(i, i + num);
            result.add(substring);
        }
        return result;
    }
}