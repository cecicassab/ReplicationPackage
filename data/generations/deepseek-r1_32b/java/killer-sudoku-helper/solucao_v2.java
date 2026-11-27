import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> result = new ArrayList<>();
        if (cageSum == null || cageSize == null) {
            return result;
        }
        int minSum = cageSize * (cageSize + 1) / 2;
        int maxSum = (19 - cageSize) * cageSize / 2;
        if (cageSum < minSum || cageSum > maxSum) {
            return result;
        }
        Set<Integer> excludeSet = new HashSet<>(exclude);
        List<Integer> current = new ArrayList<>();
        backtrack(current, 1, 0, cageSize, cageSum, excludeSet, result);
        return result;
    }

    private void backtrack(List<Integer> current, int start, int currentSum, int cageSize, int cageSum, Set<Integer> excludeSet, List<List<Integer>> result) {
        if (current.size() == cageSize) {
            if (currentSum == cageSum) {
                result.add(new ArrayList<>(current));
            }
            return;
        }

        for (int d = start; d <= 9; d++) {
            if (excludeSet.contains(d)) {
                continue;
            }
            if (currentSum + d > cageSum) {
                break;
            }
            current.add(d);
            backtrack(current, d + 1, currentSum + d, cageSize, cageSum, excludeSet, result);
            current.remove(current.size() - 1);
        }
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, new ArrayList<>());
    }
}