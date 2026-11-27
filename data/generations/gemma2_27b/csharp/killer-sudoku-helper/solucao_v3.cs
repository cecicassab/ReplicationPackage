public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var digits = Enumerable.Range(1, 9).Except(exclude);
        return GetCombinations(digits, size, sum, new int[size], 0);
    }

    private static IEnumerable<int[]> GetCombinations(IEnumerable<int> digits, int size, int targetSum, int[] combination, int index)
    {
        if (index == size)
        {
            if (combination.Sum() == targetSum)
            {
                yield return (int[])combination.Clone();
            }
            yield break;
        }

        foreach (var digit in digits)
        {
            combination[index] = digit;
            foreach (var subCombination in GetCombinations(digits, size, targetSum, combination, index + 1))
            {
                yield return subCombination;
            }
        }
    }
}