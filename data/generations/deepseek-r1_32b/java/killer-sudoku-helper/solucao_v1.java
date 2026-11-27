import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

public class KillerSudokuHelper {

    private List<List<Integer>> generateCombinations(int cageSum, int cageSize) {
        List<List<Integer>> result = new ArrayList<>();
        backtrack(result, new ArrayList<>(), 1, cageSum, cageSize, 0);
        return result;
    }

    private void backtrack(List<List<Integer>> result, List<Integer> current, int start, int remainingSum, int cageSize, int currentSize) {
        if (currentSize == cageSize) {
            if (remainingSum == 0) {
                result.add(new ArrayList<>(current));
            }
            return;
        }

        for (int i = start; i <= 9; i++) {
            if (i > remainingSum) {
                continue;
            }
            current.add(i);
            backtrack(result, current, i + 1, remainingSum - i, cageSize, currentSize + 1);
            current.remove(current.size() - 1);
        }
    }

    public List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        if (cageSum == null || cageSize == null) {
            return new ArrayList<>();
        }
        int sum = cageSum.intValue();
        int size = cageSize.intValue();
        List<List<Integer>> allCombinations = generateCombinations(sum, size);
        if (exclude != null && !exclude.isEmpty()) {
            Set<Integer> excludeSet = new HashSet<>(exclude);
            List<List<Integer>> filtered = new ArrayList<>();
            for (List<Integer> combo : allCombinations) {
                boolean valid = true;
                for (int num : combo) {
                    if (excludeSet.contains(num)) {
                        valid = false;
                        break;
                    }
                }
                if (valid) {
                    filtered.add(combo);
                }
            }
            allCombinations = filtered;
        }
        return allCombinations;
    }

    public List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        if (cageSum == null || cageSize == null) {
            return new ArrayList<>();
        }
        int sum = cageSum.intValue();
        int size = cageSize.intValue();
        return combinationsInCage(sum, size, null);
    }
}