public static class Knapsack
{
    public static int MaximumValue(int maximumWeight, (int weight, int value)[] items)
    {
        int[] dp = new int[maximumWeight + 1];
        
        foreach (var item in items)
        {
            for (int w = maximumWeight; w >= item.weight; w--)
            {
                if (w - item.weight >= 0)
                {
                    dp[w] = Math.Max(dp[w], dp[w - item.weight] + item.value);
                }
            }
        }
        
        return dp[maximumWeight];
    }
}