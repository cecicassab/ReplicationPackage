using System;
using System.Collections.Generic;
using System.Linq;

public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var allowedNumbers = Enumerable.Range(1, 9)
                                      .Except(exclude)
                                      .ToList();
        
        var result = new List<int[]>();
        GenerateCombinations(allowedNumbers, size, 0, new List<int>(), result, sum);
        
        result.Sort((a, b) =>
        {
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] != b[i]) return a[i].CompareTo(b[i]);
            }
            return 0;
        });
        
        return result;
    }
    
    private static void GenerateCombinations(List<int> allowedNumbers, int size, int start, List<int> current, List<int[]> result, int targetSum)
    {
        if (current.Count == size)
        {
            if (current.Sum() == targetSum)
            {
                result.Add(current.ToArray());
            }
            return;
        }
        
        for (int i = start; i < allowedNumbers.Count; i++)
        {
            current.Add(allowedNumbers[i]);
            GenerateCombinations(allowedNumbers, size, i + 1, current, result, targetSum);
            current.RemoveAt(current.Count - 1);
        }
    }
}