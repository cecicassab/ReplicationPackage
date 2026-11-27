import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> result = new ArrayList<>();
        List<Integer> current = new ArrayList<>();
        backtrack(cageSum, cageSize, exclude, result, current);
        return result;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, Collections.emptyList());
    }

    private void backtrack(int sum, int size, List<Integer> exclude, List<List<Integer>> result, List<Integer> current) {
        if (size == 0) {
            if (sum == 0) {
                result.add(new ArrayList<>(current));
            }
            return;
        }
        for (int i = 1; i <= 9; i++) {
            if (exclude.contains(i)) {
                continue;
            }
            if (current.contains(i)) {
                continue;
            }
            current.add(i);
            backtrack(sum - i, size - 1, exclude, result, current);
            current.remove(current.size() - 1);
        }
    }

}