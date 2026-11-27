using System;
using System.Collections.Generic;
using System.Linq;

public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var validNumbers = Enumerable.Range(1, 9).Where(n => !exclude.Contains(n)).ToArray();
        var result = new List<int[]>();

        GenerateCombinations(validNumbers, size, sum, new List<int>(), result);

        return result.OrderBy(c => string.Join("", c));
    }

    private static void GenerateCombinations(int[] numbers, int size, int remainingSum, List<int> currentCombination, List<int[]> result)
    {
        if (remainingSum == 0 && currentCombination.Count == size)
        {
            result.Add(currentCombination.ToArray());
            return;
        }

        if (remainingSum < 0 || currentCombination.Count >= size)
        {
            return;
        }

        for (int i = 0; i < numbers.Length; i++)
        {
            var newCombination = new List<int>(currentCombination) { numbers[i] };
            var newNumbers = numbers.Skip(i + 1).ToArray();
            GenerateCombinations(newNumbers, size, remainingSum - numbers[i], newCombination, result);
        }
    }
}