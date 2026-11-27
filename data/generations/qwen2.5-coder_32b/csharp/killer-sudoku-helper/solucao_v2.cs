public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var results = new List<int[]>();
        var combination = new int[size];
        FindCombinations(1, 0, sum, size, combination, results, exclude);
        return results;
    }

    private static void FindCombinations(int start, int index, int sum, int size, int[] combination, List<int[]> results, int[] exclude)
    {
        if (index == size)
        {
            if (sum == 0)
            {
                results.Add((int[])combination.Clone());
            }
            return;
        }

        for (int i = start; i <= 9; i++)
        {
            if (exclude.Contains(i)) continue;
            combination[index] = i;
            FindCombinations(i + 1, index + 1, sum - i, size, combination, results, exclude);
        }
    }
}