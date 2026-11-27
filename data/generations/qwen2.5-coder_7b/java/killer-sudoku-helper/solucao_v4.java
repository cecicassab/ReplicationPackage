import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> validCombinations = new ArrayList<>();
        generateCombinations(cageSum, cageSize, new ArrayList<>(), validCombinations, exclude);
        Collections.sort(validCombinations, (a, b) -> a.toString().compareTo(b.toString()));
        return validCombinations;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, new ArrayList<>());
    }

    private void generateCombinations(Integer cageSum, Integer cageSize, List<Integer> current, List<List<Integer>> validCombinations, List<Integer> exclude) {
        if (cageSize == 0) {
            if (cageSum == 0) {
                if (isValidCombination(current, exclude)) {
                    validCombinations.add(new ArrayList<>(current));
                }
            }
            return;
        }

        for (int i = 1; i <= 9; i++) {
            if (!current.contains(i) && !exclude.contains(i)) {
                current.add(i);
                generateCombinations(cageSum - i, cageSize - 1, current, validCombinations, exclude);
                current.remove(current.size() - 1);
            }
        }
    }

    private boolean isValidCombination(List<Integer> combination, List<Integer> exclude) {
        for (Integer num : combination) {
            if (exclude.contains(num)) {
                return false;
            }
        }
        return true;
    }

}