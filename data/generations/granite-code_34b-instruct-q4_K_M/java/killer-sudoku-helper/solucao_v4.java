import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

public class KillerSudokuHelper {

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<List<Integer>> combinations = new ArrayList<>();
        List<Integer> combination = new ArrayList<>();
        int remainingSum = cageSum;
        for (int i = 9; i >= 1; i--) {
            if (exclude.contains(i)) {
                continue;
            }
            if (remainingSum - i >= 0) {
                combination.add(i);
                remainingSum -= i;
                if (combination.size() == cageSize) {
                    combinations.add(combination);
                    combination = new ArrayList<>();
                    remainingSum = cageSum;
                }
            }
        }
        return combinations;
    }

    List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, Collections.emptyList());
    }

}