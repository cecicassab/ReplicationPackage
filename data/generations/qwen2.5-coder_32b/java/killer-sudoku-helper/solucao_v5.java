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
        Set<Integer> usedNumbers = new HashSet<>();
        findCombinations(cageSum, cageSize, 1, new ArrayList<>(), result, usedNumbers);
        return result;
    }

    private void findCombinations(Integer cageSum, Integer cageSize, Integer start, List<Integer> current, List<List<Integer>> result, Set<Integer> usedNumbers) {
        if (current.size() == cageSize) {
            if (sum(current) == cageSum) {
                result.add(new ArrayList<>(current));
            }
            return;
        }

        for (int i = start; i <= 9; i++) {
            if (!usedNumbers.contains(i)) {
                current.add(i);
                usedNumbers.add(i);
                findCombinations(cageSum, cageSize, i + 1, current, result, usedNumbers);
                current.remove(current.size() - 1);
                usedNumbers.remove(i);
            }
        }
    }

    private int sum(List<Integer> list) {
        int sum = 0;
        for (int num : list) {
            sum += num;
        }
        return sum;
    }
}