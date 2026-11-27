public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var digits = Enumerable.Range(1, 9).Except(exclude);
        return CombinationsRecursive(digits, sum, size, new int[size]);
    }

    private static IEnumerable<int[]> CombinationsRecursive(IEnumerable<int> digits, int targetSum, int size, int[] combination)
    {
        if (size == 0)
        {
            if (combination.Sum() == targetSum)
            {
                yield return combination;
            }
            yield break;
        }

        foreach (var digit in digits)
        {
            var newCombination = combination.Concat(new[] { digit }).ToArray();
            yield return* CombinationsRecursive(digits.Where(d => d != digit), targetSum, size - 1, newCombination);
        }
    }
}