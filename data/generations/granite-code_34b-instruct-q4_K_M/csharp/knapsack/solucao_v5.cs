public static class Knapsack
{
    public static int MaximumValue(int maximumWeight, (int weight, int value)[] items)
    {
        var n = items.Length;
        var dp = new int[n + 1, maximumWeight + 1];

        for (var i = 0; i <= n; i++)
        {
            for (var w = 0; w <= maximumWeight; w++)
            {
                if (i == 0 || w == 0)
                {
                    dp[i, w] = 0;
                }
                else if (items[i - 1].weight <= w)
                {
                    dp[i, w] = Math.Max(
                        dp[i - 1, w],
                        dp[i - 1, w - items[i - 1].weight] + items[i - 1].value);
                }
                else
                {
                    dp[i, w] = dp[i - 1, w];
                }
            }
        }

        return dp[n, maximumWeight];
    }
}