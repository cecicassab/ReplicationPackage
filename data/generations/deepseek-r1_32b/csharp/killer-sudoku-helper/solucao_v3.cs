using System;
using System.Collections.Generic;
using System.Linq;

public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        int minSum = size * (size + 1) / 2;
        int maxSum = (size * (19 - size)) / 2;
        if (sum < minSum || sum > maxSum)
        {
            return new List<int[]>();
        }

        HashSet<int> excludeSet = new HashSet<int>(exclude);
        List<int[]> result = new List<int[]>();
        Helper(new int[0], 0, 1, size, sum, excludeSet, result);
        return result.OrderBy(c => string.Join(",", c)).Select(c => c.ToArray());
    }

    private static void Helper(int[] current, int currentSum, int start, int size, int sum, HashSet<int> excludeSet, List<int[]> result)
    {
        int k = current.Length;
        if (k == size)
        {
            if (currentSum == sum)
            {
                result.Add((int[])current.Clone());
            }
            return;
        }

        for (int d = start; d <= 9; d++)
        {
            if (excludeSet.Contains(d))
            {
                continue;
            }

            int n = size - k - 1;
            if (n == 0)
            {
                if (currentSum + d == sum)
                {
                    int[] newCombination = current.Concat(new[] { d }).ToArray();
                    result.Add(newCombination);
                }
            }
            else
            {
                int minSum = (2 * d + n + 1) * n / 2;
                int maxSum = (19 - n) * n / 2;
                int requiredSum = sum - currentSum - d;

                if (requiredSum < minSum || requiredSum > maxSum)
                {
                    continue;
                }

                int[] newCurrent = current.Concat(new[] { d }).ToArray();
                Helper(newCurrent, currentSum + d, d + 1, size, sum, excludeSet, result);
            }
        }
    }
}