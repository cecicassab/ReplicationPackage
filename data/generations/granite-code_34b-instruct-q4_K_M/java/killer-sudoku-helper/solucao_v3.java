import java.util.ArrayList;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> result = new ArrayList<>();
        List<Integer> current = new ArrayList<>();
        backtrack(cageSum, cageSize, exclude, result, current);
        return result;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        List<List<Integer>> result = new ArrayList<>();
        List<Integer> current = new ArrayList<>();
        backtrack(cageSum, cageSize, new ArrayList<>(), result, current);
        return result;
    }

    private void backtrack(int target, int size, List<Integer> exclude, List<List<Integer>> result, List<Integer> current) {
        if (current.size() == size) {
            if (target == current.stream().mapToInt(Integer::intValue).sum()) {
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
            backtrack(target, size, exclude, result, current);
            current.remove(current.size() - 1);
        }
    }

}