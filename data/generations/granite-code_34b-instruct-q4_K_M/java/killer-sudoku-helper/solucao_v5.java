import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> result = new ArrayList<>();
        List<Integer> current = new ArrayList<>();
        backtrack(cageSum, cageSize, exclude, current, result);
        return result;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, Collections.emptyList());
    }

    void backtrack(int target, int count, List<Integer> exclude, List<Integer> current, List<List<Integer>> result) {
        if (count == 0) {
            if (target == 0) {
                result.add(new ArrayList<>(current));
            }
            return;
        }
        for (int i = 1; i <= 9; i++) {
            if (excluded.contains(i)) {
                continue;
            }
            if (current.contains(i)) {
                continue;
            }
            current.add(i);
            backtrack(target - i, count - 1, excluded, current, result);
            current.remove(current.size() - 1);
        }
    }

}