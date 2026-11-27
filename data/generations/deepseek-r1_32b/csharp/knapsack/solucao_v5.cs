public static class Knapsack
{
    public static int MaximumValue(int maximumWeight, (int weight, int value)[] items)
    {
        int[] dp = new int[maximumWeight + 1];
        foreach (var item in items)
        {
            if (item.weight > maximumWeight)
                continue;
            for (int w = maximumWeight; w >= item.weight; w--)
            {
                if (dp[w - item.weight] + item.value > dp[w])
                {
                    dp[w] = dp[w - item.weight] + item.value;
                }
            }
        }
        int maxVal = 0;
        foreach (int val in dp)
        {
            if (val > maxVal)
                maxVal = val;
        }
        return maxVal;
    }
}