import java.util.ArrayList;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> result = new ArrayList<>();
        generateCombinations(1, cageSum, cageSize, new ArrayList<>(), result, exclude);
        return result;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, new ArrayList<>());
    }

    private void generateCombinations(int start, int remainingSum, int remainingSize, List<Integer> current, List<List<Integer>> result, List<Integer> exclude) {
        if (remainingSize == 0) {
            if (remainingSum == 0) {
                result.add(new ArrayList<>(current));
            }
            return;
        }

        for (int i = start; i <= 9; i++) {
            if (!exclude.contains(i)) {
                current.add(i);
                generateCombinations(i + 1, remainingSum - i, remainingSize - 1, current, result, exclude);
                current.remove(current.size() - 1);
            }
        }
    }
}