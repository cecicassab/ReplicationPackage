import java.util.ArrayList;
import java.util.List;

class Series {
    private String digits;

    Series(String string) {
        this.digits = string;
    }

    List<String> slices(int num) {
        if (num > digits.length()) {
            throw new IllegalArgumentException("Slice length cannot be greater than string length");
        }

        List<String> slices = new ArrayList<>();
        for (int i = 0; i <= digits.length() - num; i++) {
            slices.add(digits.substring(i, i + num));
        }
        return slices;
    }
}