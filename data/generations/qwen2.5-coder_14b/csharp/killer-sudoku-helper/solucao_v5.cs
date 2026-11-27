using System;
using System.Collections.Generic;
using System.Linq;

public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var digits = Enumerable.Range(1, 9).Except(exclude).ToArray();
        var combinations = new List<int[]>();

        GenerateCombinations(digits, sum, size, 0, new int[size], combinations);

        return combinations.OrderBy(c => string.Join("", c));
    }

    private static void GenerateCombinations(int[] digits, int sum, int size, int index, int[] current, List<int[]> combinations)
    {
        if (index == size)
        {
            if (current.Sum() == sum)
            {
                combinations.Add((int[])current.Clone());
            }
            return;
        }

        for (int i = 0; i < digits.Length; i++)
        {
            current[index] = digits[i];
            GenerateCombinations(digits.Skip(i + 1).ToArray(), sum, size, index + 1, current, combinations);
        }
    }
}