public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var digits = Enumerable.Range(1, 9).Except(exclude);
        return CombinationsRecursive(digits.ToArray(), sum, size, new int[size]);
    }

    private static IEnumerable<int[]> CombinationsRecursive(int[] digits, int targetSum, int size, int[] currentCombination)
    {
        if (size == 0)
        {
            if (currentCombination.Sum() == targetSum)
            {
                yield return (int[])currentCombination.Clone();
            }
            yield break;
        }

        foreach (var digit in digits)
        {
            currentCombination[currentCombination.Length - size] = digit;
            yield return* CombinationsRecursive(digits.Where(d => d != digit).ToArray(), targetSum, size - 1, currentCombination);
        }
    }
}