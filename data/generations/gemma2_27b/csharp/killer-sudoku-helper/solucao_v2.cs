public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var numbers = Enumerable.Range(1, 9).Except(exclude);
        return CombinationsRecursive(numbers, sum, size, new int[size]);
    }

    private static IEnumerable<int[]> CombinationsRecursive(IEnumerable<int> numbers, int targetSum, int size, int[] currentCombination)
    {
        if (size == 0)
        {
            if (currentCombination.Sum() == targetSum)
            {
                yield return (int[])currentCombination.Clone();
            }
            yield break;
        }

        foreach (var number in numbers)
        {
            currentCombination[currentCombination.Length - size] = number;
            yield return* CombinationsRecursive(numbers.Where(n => n > number), targetSum, size - 1, currentCombination);
        }
    }
}