To solve this problem, we need to generate all possible combinations of digits that sum up to a given target sum, using a specified number of digits. Additionally, we need to exclude certain digits from being used in the combinations.

### Approach
1. **Problem Analysis**: We need to find all combinations of `cageSize` digits that sum up to `cageSum`. Each digit must be between 1 and 9, and we must exclude any digits specified in the `exclude` list.

2. **Recursive Backtracking**: We use a recursive approach with backtracking to explore all possible combinations. This method allows us to build combinations incrementally and backtrack when a combination is no longer viable.

3. **Pruning**: To optimize the search, we prune branches where the remaining sum cannot be achieved with the remaining digits. This is done by calculating the minimum and maximum possible sums for the remaining digits and checking if the remaining sum falls within this range.

4. **Efficiency**: Using a set for the exclude list allows for O(1) time complexity checks for excluded digits, improving efficiency.

### Solution Code
```java
import java.util.ArrayList;
import java.util.HashSet;
import java.util.List;
import java.util.Set;

public class KillerSudokuHelper {

    private void helper(int cageSum, int cageSize, Set<Integer> excludeSet, List<Integer> currentCombination, int start, int currentSum, List<List<Integer>> result) {
        if (currentCombination.size() == cageSize) {
            if (currentSum == cageSum) {
                result.add(new ArrayList<>(currentCombination));
            }
            return;
        }

        for (int i = start; i <= 9; i++) {
            if (excludeSet.contains(i)) {
                continue;
            }

            if (currentSum + i > cageSum) {
                break;
            }

            int remainingSum = cageSum - (currentSum + i);
            int remainingNumbers = cageSize - currentCombination.size() - 1;

            if (remainingNumbers == 0) {
                if (remainingSum == 0) {
                    currentCombination.add(i);
                    result.add(new ArrayList<>(currentCombination));
                    currentCombination.remove(currentCombination.size() - 1);
                }
                continue;
            }

            int minPossible = (i + 1) * remainingNumbers + (remainingNumbers * (remainingNumbers - 1)) / 2;
            int maxPossible = (9 + (9 - remainingNumbers + 1)) * remainingNumbers / 2;

            if (remainingSum < minPossible || remainingSum > maxPossible) {
                continue;
            }

            currentComb