using System;
using System.Collections.Generic;
using System.Linq;

public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var result = new List<int[]>();
        GenerateCombinations(sum, size, exclude, new List<int>(), 0, result);
        return result.OrderBy(c => string.Join("", c));
    }

    private static void GenerateCombinations(int sum, int size, int[] exclude, List<int> current, int start, List<int[]> result)
    {
        if (current.Count == size)
        {
            if (current.Sum() == sum && current.Except(exclude).Count() == current.Count)
            {
                result.Add(current.ToArray());
            }
            return;
        }

        for (int i = start; i <= 9; i++)
        {
            if (!current.Contains(i) && !exclude.Contains(i))
            {
                current.Add(i);
                GenerateCombinations(sum, size, exclude, current, i + 1, result);
                current.RemoveAt(current.Count - 1);
            }
        }
    }
}