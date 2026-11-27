import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> result = new ArrayList<>();
        generateCombinations(cageSum, cageSize, 1, new ArrayList<>(), result, exclude);
        Collections.sort(result, (a, b) -> a.get(0) - b.get(0));
        return result;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, new ArrayList<>());
    }

    private void generateCombinations(Integer cageSum, Integer cageSize, Integer start, List<Integer> current, List<List<Integer>> result, List<Integer> exclude) {
        if (cageSize == 0) {
            if (cageSum == 0) {
                if (current.stream().noneMatch(exclude::contains)) {
                    result.add(new ArrayList<>(current));
                }
            }
            return;
        }
        for (int i = start; i <= 9; i++) {
            current.add(i);
            generateCombinations(cageSum - i, cageSize - 1, i + 1, current, result, exclude);
            current.remove(current.size() - 1);
        }
    }

}