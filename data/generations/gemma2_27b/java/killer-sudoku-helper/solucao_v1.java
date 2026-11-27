import java.util.ArrayList;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> combinations = new ArrayList<>();
        combinationsInCageHelper(cageSum, cageSize, exclude, new ArrayList<>(), combinations);
        return combinations;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        List<List<Integer>> combinations = new ArrayList<>();
        combinationsInCageHelper(cageSum, cageSize, new ArrayList<>(), new ArrayList<>(), combinations);
        return combinations;
    }

    private void combinationsInCageHelper(Integer cageSum, Integer cageSize, List<Integer> exclude, List<Integer> currentCombination, List<List<Integer>> combinations) {
        if (currentCombination.size() == cageSize) {
            if (cageSum == currentCombination.stream().mapToInt(Integer::intValue).sum()) {
                combinations.add(new ArrayList<>(currentCombination));
            }
            return;
        }

        for (int i = 1; i <= 9; i++) {
            if (!exclude.contains(i) && !currentCombination.contains(i)) {
                currentCombination.add(i);
                combinationsInCageHelper(cageSum, cageSize, exclude, currentCombination, combinations);
                currentCombination.remove(currentCombination.size() - 1);
            }
        }
    }
}