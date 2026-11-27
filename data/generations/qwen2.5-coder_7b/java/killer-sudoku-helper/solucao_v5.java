import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> validCombinations = new ArrayList<>();
        generateCombinations(cageSum, cageSize, new ArrayList<>(), validCombinations, exclude);
        Collections.sort(validCombinations, (a, b) -> {
            for (int i = 0; i < Math.min(a.size(), b.size()); i++) {
                if (!a.get(i).equals(b.get(i))) {
                    return a.get(i) - b.get(i);
                }
            }
            return a.size() - b.size();
        });
        return validCombinations;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, new ArrayList<>());
    }

    private void generateCombinations(Integer cageSum, Integer cageSize, List<Integer> current, List<List<Integer>> validCombinations, List<Integer> exclude) {
        if (cageSize == 0) {
            if (cageSum == 0) {
                validCombinations.add(new ArrayList<>(current));
            }
            return;
        }
        for (int i = 1; i <= 9; i++) {
            if (!exclude.contains(i) && !current.contains(i)) {
                current.add(i);
                generateCombinations(cageSum - i, cageSize - 1, current, validCombinations, exclude);
                current.remove(current.size() - 1);
            }
        }
    }

}