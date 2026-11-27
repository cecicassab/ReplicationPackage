public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var combinations = new List<int[]>();
        var usedDigits = new bool[10];

        void GenerateCombinations(int[] current, int remainingSum, int remainingSize)
        {
            if (remainingSize == 0)
            {
                if (remainingSum == 0)
                {
                    combinations.Add(current.ToArray());
                }
                return;
            }

            for (int i = 1; i <= 9; i++)
            {
                if (!usedDigits[i] && !exclude.Contains(i))
                {
                    usedDigits[i] = true;
                    current[current.Length - remainingSize] = i;
                    GenerateCombinations(current, remainingSum - i, remainingSize - 1);
                    usedDigits[i] = false;
                }
            }
        }

        GenerateCombinations(new int[size], sum, size);
        return combinations;
    }
}