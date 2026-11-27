using System;
using System.Collections.Generic;
using System.Linq;

public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var digits = Enumerable.Range(1, 9).Except(exclude).ToArray();
        return FindCombinations(digits, sum, size, new int[size]);
    }

    private static IEnumerable<int[]> FindCombinations(int[] digits, int sum, int size, int[] current)
    {
        if (size == 0)
        {
            if (current.Sum() == sum)
                yield return (int[])current.Clone();
            yield break;
        }

        for (int i = 0; i < digits.Length; i++)
        {
            current[size - 1] = digits[i];
            var remainingDigits = digits.Skip(i + 1).ToArray();
            foreach (var combination in FindCombinations(remainingDigits, sum, size - 1, current))
                yield return combination;
        }
    }
}