import java.util.ArrayList;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> allCombinations = new ArrayList<>();
        backtrack(allCombinations, new ArrayList<>(), 1, 0, cageSum, cageSize);
        List<List<Integer>> filtered = new ArrayList<>();
        for (List<Integer> combo : allCombinations) {
            boolean valid = true;
            for (int num : combo) {
                if (exclude.contains(num)) {
                    valid = false;
                    break;
                }
            }
            if (valid) {
                filtered.add(combo);
            }
        }
        return filtered;
    }

    private void backtrack(List<List<Integer>> result, List<Integer> current, int start, int currentSum, int cageSum, int cageSize) {
        if (current.size() == cageSize) {
            if (currentSum == cageSum) {
                result.add(new ArrayList<>(current));
            }
            return;
        }

        for (int i = start; i <= 9; i++) {
            if (currentSum + i > cageSum) {
                continue;
            }
            current.add(i);
            backtrack(result, current, i + 1, currentSum + i, cageSum, cageSize);
            current.remove(current.size() - 1);
        }
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, new ArrayList<>());
    }
}