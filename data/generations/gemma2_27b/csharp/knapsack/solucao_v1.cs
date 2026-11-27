public static class Knapsack
{
    public static int MaximumValue(int maximumWeight, (int weight, int value)[] items)
    {
        int[,] dp = new int[items.Length + 1, maximumWeight + 1];

        for (int i = 1; i <= items.Length; i++)
        {
            for (int w = 1; w <= maximumWeight; w++)
            {
                if (items[i - 1].weight <= w)
                {
                    dp[i, w] = Math.Max(
                        items[i - 1].value + dp[i - 1, w - items[i - 1].weight],
                        dp[i - 1, w]
                    );
                }
                else
                {
                    dp[i, w] = dp[i - 1, w];
                }
            }
        }

        return dp[items.Length, maximumWeight];
    }
}