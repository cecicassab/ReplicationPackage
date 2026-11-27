public static class Knapsack
{
    public static int MaximumValue(int maximumWeight, (int weight, int value)[] items)
    {
        int[] dp = new int[maximumWeight + 1];
        foreach (var item in items)
        {
            int weight = item.weight;
            int value = item.value;
            for (int w = maximumWeight; w >= weight; w--)
            {
                dp[w] = Math.Max(dp[w], dp[w - weight] + value);
            }
        }
        return dp[maximumWeight];
    }
}