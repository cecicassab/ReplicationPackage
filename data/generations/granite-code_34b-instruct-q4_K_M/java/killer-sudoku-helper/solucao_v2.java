import java.util.ArrayList;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> combinations = new ArrayList<>();
        List<Integer> currentCombination = new ArrayList<>();
        backtrack(cageSum, cageSize, exclude, combinations, currentCombination);
        return combinations;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        List<List<Integer>> combinations = new ArrayList<>();
        List<Integer> currentCombination = new ArrayList<>();
        backtrack(cageSum, cageSize, new ArrayList<>(), combinations, currentCombination);
        return combinations;
    }

    private void backtrack(int cageSum, int cageSize, List<Integer> exclude, List<List<Integer>> combinations, List<Integer> currentCombination) {
        if (cageSize == 0) {
            combinations.add(new ArrayList<>(currentCombination));
            return;
        }
        for (int i = 1; i <= 9; i++) {
            if (exclude.contains(i)) {
                continue;
            }
            if (currentCombination.contains(i)) {
                continue;
            }
            if (currentCombination.size() > 0 && currentCombination.get(currentCombination.size() - 1) > i) {
                continue;
            }
            if (currentCombination.stream().mapToInt(Integer::intValue).sum() + i > cageSum) {
                continue;
            }
            currentCombination.add(i);
            backtrack(cageSum, cageSize - 1, exclude, combinations, currentCombination);
            currentCombination.remove(currentCombination.size() - 1);
        }
    }
}