public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var results = new List<int[]>();
        var combination = new int[size];
        Backtrack(0, 1, sum, size, combination, results, exclude);
        return results;
    }

    private static void Backtrack(int index, int start, int sum, int size, int[] combination, List<int[]> results, int[] exclude)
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
            if (Array.IndexOf(exclude, i) >= 0) continue;
            combination[index] = i;
            Backtrack(index + 1, i + 1, sum - i, size, combination, results, exclude);
        }
    }
}