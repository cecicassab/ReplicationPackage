import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> allCombinations = combinationsInCage(cageSum, cageSize);
        List<List<Integer>> validCombinations = new ArrayList<>();

        for (List<Integer> combination : allCombinations) {
            if (Collections.disjoint(combination, exclude)) {
                validCombinations.add(combination);
            }
        }

        return validCombinations;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        List<List<Integer>> result = new ArrayList<>();
        generateCombinations(1, cageSum, cageSize, new ArrayList<>(), result);
        return result;
    }

    private void generateCombinations(int start, int targetSum, int targetSize, List<Integer> current, List<List<Integer>> result) {
        if (targetSize == 0) {
            if (targetSum == 0) {
                result.add(new ArrayList<>(current));
            }
            return;
        }

        for (int i = start; i <= 9; i++) {
            if (targetSum - i < 0) {
                break;
            }
            current.add(i);
            generateCombinations(i + 1, targetSum - i, targetSize - 1, current, result);
            current.remove(current.size() - 1);
        }
    }
}