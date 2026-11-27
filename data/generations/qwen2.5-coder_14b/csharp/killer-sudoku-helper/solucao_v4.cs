using System;
using System.Collections.Generic;
using System.Linq;

public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var digits = Enumerable.Range(1, 9).Except(exclude).ToList();
        var combinations = new List<int[]>();

        GenerateCombinations(digits, sum, size, 0, new List<int>(), combinations);

        return combinations.OrderBy(c => string.Join("", c));
    }

    private static void GenerateCombinations(List<int> digits, int sum, int size, int currentSum, List<int> currentCombination, List<int[]> combinations)
    {
        if (currentCombination.Count == size)
        {
            if (currentSum == sum)
            {
                combinations.Add(currentCombination.ToArray());
            }
            return;
        }

        for (int i = 0; i < digits.Count; i++)
        {
            var digit = digits[i];
            if (currentSum + digit > sum) continue;

            currentCombination.Add(digit);
            GenerateCombinations(digits.Skip(i + 1).ToList(), sum, size, currentSum + digit, currentCombination, combinations);
            currentCombination.RemoveAt(currentCombination.Count - 1);
        }
    }
}