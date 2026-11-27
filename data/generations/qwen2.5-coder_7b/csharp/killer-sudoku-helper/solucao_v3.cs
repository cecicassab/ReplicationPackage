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

    private static void GenerateCombinations(int[] numbers, int size, int remainingSum, List<int> current, List<int[]> result)
    {
        if (current.Count == size)
        {
            if (remainingSum == 0)
            {
                result.Add(current.ToArray());
            }
            return;
        }

        for (int i = 0; i < numbers.Length; i++)
        {
            var newNumbers = numbers.Skip(i + 1).ToArray();
            GenerateCombinations(newNumbers, size, remainingSum - numbers[i], current.Concat(new[] { numbers[i] }).ToList(), result);
        }
    }
}