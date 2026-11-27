import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> combinations = new ArrayList<>();
        combinationsInCageHelper(cageSum, cageSize, new ArrayList<>(), exclude, combinations);
        return combinations;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, new ArrayList<>());
    }

    private void combinationsInCageHelper(Integer cageSum, Integer cageSize, List<Integer> currentCombination, List<Integer> exclude, List<List<Integer>> combinations) {
        if (currentCombination.size() == cageSize) {
            if (currentCombination.stream().mapToInt(Integer::intValue).sum() == cageSum) {
                List<Integer> sortedCombination = new ArrayList<>(currentCombination);
                sortedCombination.sort(null);
                if (!combinations.contains(sortedCombination)) {
                    combinations.add(sortedCombination);
                }
            }
            return;
        }

        for (int i = 1; i <= 9; i++) {
            if (!currentCombination.contains(i) && !exclude.contains(i)) {
                currentCombination.add(i);
                combinationsInCageHelper(cageSum, cageSize, currentCombination, exclude, combinations);
                currentCombination.remove(currentCombination.size() - 1);
            }
        }
    }
}