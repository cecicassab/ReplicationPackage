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

    private void generateCombinations(Integer cageSum, Integer cageSize, List<Integer> current, List<List<Integer>> result, List<Integer> exclude) {
        if (cageSize == 0) {
            if (cageSum == 0) {
                if (isValidCombination(current, exclude)) {
                    result.add(new ArrayList<>(current));
                }
            }
            return;
        }

        for (int i = 1; i <= 9; i++) {
            if (!current.contains(i) && !exclude.contains(i)) {
                current.add(i);
                generateCombinations(cageSum - i, cageSize - 1, current, result, exclude);
                current.remove(current.size() - 1);
            }
        }
    }

    private boolean isValidCombination(List<Integer> combination, List<Integer> exclude) {
        List<Integer> combined = new ArrayList<>(combination);
        combined.addAll(exclude);
        Collections.sort(combined);
        for (int i = 0; i < combined.size() - 1; i++) {
            if (combined.get(i) == combined.get(i + 1)) {
                return false;
            }
        }
        return true;
    }

}