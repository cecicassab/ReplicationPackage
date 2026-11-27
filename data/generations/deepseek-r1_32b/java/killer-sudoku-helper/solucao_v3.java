import java.util.ArrayList;
import java.util.List;

public class KillerSudokuHelper {

    public List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize, List<Integer> exclude) {
        List<Integer> excludeList = exclude != null ? exclude : new ArrayList<>();
        List<Integer> available = new ArrayList<>();
        for (int i = 1; i <= 9; i++) {
            if (!excludeList.contains(i)) {
                available.add(i);
            }
        }
        if (available.size() < cageSize) {
            return new ArrayList<>();
        }
        int minSum = 0;
        for (int i = 0; i < cageSize; i++) {
            minSum += available.get(i);
        }
        int maxSum = 0;
        for (int i = available.size() - cageSize; i < available.size(); i++) {
            maxSum += available.get(i);
        }
        if (cageSum < minSum || cageSum > maxSum) {
            return new ArrayList<>();
        }
        List<List<Integer>> result = new ArrayList<>();
        List<Integer> current = new ArrayList<>();
        backtrack(available, cageSize, cageSum, current, 0, 0, result);
        return result;
    }

    public List<List<Integer>> combinationsInCage(Integer cageSum, Integer cageSize) {
        return combinationsInCage(cageSum, cageSize, new ArrayList<>());
    }

    private static void backtrack(List<Integer> available, int cageSize, int cageSum, List<Integer> current, int start, int currentSum, List<List<Integer>> result) {
        if (current.size() == cageSize) {
            if (currentSum == cageSum) {
                result.add(new ArrayList<>(current));
            }
            return;
        }
        for (int i = start; i < available.size(); i++) {
            int num = available.get(i);
            if (currentSum + num > cageSum) {
                continue;
            }
            int remaining = cageSize - current.size() - 1;
            if (remaining > 0) {
                int minNextSum = 0;
                int minStart = i + 1;
                int minEnd = minStart + remaining - 1;
                if (minEnd >= available.size()) {
                    continue;
                }
                for (int j = minStart; j <= minEnd; j++) {
                    minNextSum += available.get(j);
                }
                int maxNextSum = 0;
                int maxStart = available.size() - remaining;
                if (maxStart < minStart) {
                    maxStart = minStart;
                }
                if (maxStart + remaining > available.size()) {
                    continue;
                }
                for (int j = maxStart; j < maxStart + remaining; j++) {
                    maxNextSum += available.get(j);
                }
                if (currentSum + num + minNextSum > cageSum) {
                    continue;
                }
                if (currentSum + num + maxNextSum < cageSum) {
                    continue;
                }
            }
            current.add(num);
            backtrack(available, cageSize, cageSum, current, i + 1, currentSum + num, result);
            current.remove(current.size() - 1);
        }
    }
}