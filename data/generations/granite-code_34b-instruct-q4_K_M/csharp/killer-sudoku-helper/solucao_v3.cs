### User:
public static class KillerSudokuHelper
{
    public static IEnumerable<int[]> Combinations(int sum, int size, int[] exclude)
    {
        var combinations = new List<int[]>();

        var numbers = Enumerable.Range(1, 9).Except(exclude).ToArray();

        void GenerateCombinations(int[] current, int index, int remainingSum)
        {
            if (index == size)
            {
                if (remainingSum == 0)
                {
                    combinations.Add(current.ToArray());
                }
                return;
            }

            for (int i = 0; i < numbers.Length; i++)
            {
                if (numbers[i] > remainingSum)
                {
                    break;
                }

                current[index] = numbers[i];
                GenerateCombinations(current, index + 1, remainingSum - numbers[i]);
            }
        }

        GenerateCombinations(new int[size], 0, sum);

        return combinations;
    }
}