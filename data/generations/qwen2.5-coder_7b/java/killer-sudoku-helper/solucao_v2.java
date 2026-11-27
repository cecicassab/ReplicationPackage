import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> result = new ArrayList<>();
        generateCombinations(cageSum, cageSize, new ArrayList<>(), result, exclude);
        Collections.sort(result, (a, b) -> a.get(0) - b.get(0));
        return result;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, new ArrayList<>());
    }

    private void generateCombinations(Integer remainingSum, Integer remainingSize, List<Integer> currentCombination, List<List<Integer>> result, List<Integer> exclude) {
        if (remainingSize == 0) {
            if (remainingSum == 0) {
                List<Integer> combination = new ArrayList<>(currentCombination);
                Collections.sort(combination);
                if (!result.contains(combination)) {
                    result.add(combination);
                }
            }
            return;
        }

        for (int i = 1; i <= 9; i++) {
            if (!exclude.contains(i) && i <= remainingSum) {
                currentCombination.add(i);
                generateCombinations(remainingSum - i, remainingSize - 1, currentCombination, result, exclude);
                currentCombination.remove(currentCombination.size() - 1);
            }
        }
    }

}