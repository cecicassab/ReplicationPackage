import java.util.ArrayList;
import java.util.List;

class Series {
    private String str;

    Series(String string) {
        this.str = string;
    }

    List<String> slices(int num) {
        List<String> result = new ArrayList<>();
        int len = str.length();
        if (num <= 0 || len < num) {
            return result;
        }
        for (int i = 0; i <= len - num; i++) {
            result.add(str.substring(i, i + num));
        }
        return result;
    }
}