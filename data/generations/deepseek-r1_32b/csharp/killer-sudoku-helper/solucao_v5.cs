using System;
using System.Collections.Generic;
using System.Linq;

public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var excludeSet = new HashSet<int>(exclude);
        var allCombinations = GenerateValidCombinations(sum, size);
        var validCombinations = allCombinations.Where(combo => !combo.Any(num => excludeSet.Contains(num))).ToList();
        return validCombinations;
    }

    private static List<int[]> GenerateValidCombinations(int sum, int size)
    {
        var result = new List<int[]>();
        Backtrack(new List<int>(), 1, sum, size, result);
        return result;
    }

    private static void Backtrack(List<int> current, int start, int remainingSum, int remainingSize, List<int[]> result)
    {
        if (remainingSize == 0)
        {
            if (remainingSum == 0)
            {
                result.Add(current.ToArray());
            }
            return;
        }

        for (int i = start; i <= 9; i++)
        {
            if (i > remainingSum)
            {
                break;
            }

            int remainingDigits = remainingSize - 1;
            int minSum = (remainingDigits) * (2 * i + 1 + remainingDigits) / 2;

            if (remainingSum < minSum)
            {
                break;
            }

            current.Add(i);
            Backtrack(current, i + 1, remainingSum - i, remainingSize - 1, result);
            current.RemoveAt(current.Count - 1);
        }
    }
}