public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var result = new List<int[]>();

        var used = new bool[10];
        foreach (var ex in exclude)
        {
            used[ex] = true;
        }

        var digits = new List<int>();
        for (int i = 1; i <= 9; i++)
        {
            if (!used[i])
            {
                digits.Add(i);
            }
        }

        void GenerateCombinations(int[] current, int index, int remaining)
        {
            if (index == size)
            {
                if (remaining == 0)
                {
                    result.Add(current.ToArray());
                }
                return;
            }

            foreach (var digit in digits)
            {
                if (digit <= remaining)
                {
                    current[index] = digit;
                    GenerateCombinations(current, index + 1, remaining - digit);
                }
            }
        }

        GenerateCombinations(new int[size], 0, sum);

        return result;
    }
}