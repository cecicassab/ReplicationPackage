public static class Knapsack
{
    public static int MaximumValue(int maximumWeight, (int weight, int value)[] items)
    {
        int[,] matrix = new int[items.Length + 1, maximumWeight + 1];

        for (int i = 0; i <= items.Length; i++)
        {
            for (int j = 0; j <= maximumWeight; j++)
            {
                if (i == 0 || j == 0)
                {
                    matrix[i, j] = 0;
                }
                else if (items[i - 1].weight <= j)
                {
                    matrix[i, j] = Math.Max(items[i - 1].value + matrix[i - 1, j - items[i - 1].weight], matrix[i - 1, j]);
                }
                else
                {
                    matrix[i, j] = matrix[i - 1, j];
                }
            }
        }

        return matrix[items.Length, maximumWeight];
    }
}