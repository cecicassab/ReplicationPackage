import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> result = new ArrayList<>();
        generateCombinations(1, cageSum, cageSize, new ArrayList<>(), result, exclude);
        Collections.sort(result, (a, b) -> {
            for (int i = 0; i < a.size(); i++) {
                if (!a.get(i).equals(b.get(i))) {
                    return a.get(i) - b.get(i);
                }
            }
            return 0;
        });
        return result;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, new ArrayList<>());
    }

    private void generateCombinations(int start, int sum, int size, List<Integer> current, List<List<Integer>> result, List<Integer> exclude) {
        if (size == 0) {
            if (sum == 0) {
                result.add(new ArrayList<>(current));
            }
            return;
        }
        for (int i = start; i <= 9; i++) {
            if (!exclude.contains(i)) {
                current.add(i);
                generateCombinations(i + 1, sum - i, size - 1, current, result, exclude);
                current.remove(current.size() - 1);
            }
        }
    }
}