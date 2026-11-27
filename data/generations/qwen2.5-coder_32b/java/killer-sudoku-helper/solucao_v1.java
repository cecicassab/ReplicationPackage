import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> allCombinations = combinationsInCage(cageSum, cageSize);
        List<List<Integer>> validCombinations = new ArrayList<>();
        
        for (List<Integer> combination : allCombinations) {
            if (combination.stream().noneMatch(exclude::contains)) {
                validCombinations.add(combination);
            }
        }
        
        return validCombinations;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        List<List<Integer>> result = new ArrayList<>();
        generateCombinations(1, cageSize, cageSum, new ArrayList<>(), result);
        return result;
    }

    private void generateCombinations(int start, int cageSize, int remainingSum, List<Integer> current, List<List<Integer>> result) {
        if (cageSize == 0) {
            if (remainingSum == 0) {
                result.add(new ArrayList<>(current));
            }
            return;
        }
        
        for (int i = start; i <= 9; i++) {
            if (remainingSum - i < 0) {
                break;
            }
            current.add(i);
            generateCombinations(i + 1, cageSize - 1, remainingSum - i, current, result);
            current.remove(current.size() - 1);
        }
    }
}