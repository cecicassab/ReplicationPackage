using System;
using System.Collections.Generic;
using System.Linq;

public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var result = new List<int[]>();

        GenerateCombinations(sum, size, 0, new List<int>(), result, exclude);

        return result.OrderBy(c => string.Join("", c));
    }

    private static void GenerateCombinations(int sum, int size, int currentSum, List<int> currentCombination, List<int[]> result, int[] exclude)
    {
        if (currentCombination.Count == size)
        {
            if (currentSum == sum && !currentCombination.Any(exclude.Contains))
            {
                result.Add(currentCombination.ToArray());
            }
            return;
        }

        for (int i = 1; i <= 9; i++)
        {
            if (currentCombination.Contains(i) || exclude.Contains(i))
                continue;

            currentCombination.Add(i);
            GenerateCombinations(sum, size, currentSum + i, currentCombination, result, exclude);
            currentCombination.RemoveAt(currentCombination.Count - 1);
        }
    }
}