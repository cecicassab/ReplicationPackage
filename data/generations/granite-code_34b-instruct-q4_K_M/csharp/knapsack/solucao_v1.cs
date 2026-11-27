public static class Knapsack
{
    public static int MaximumValue(int maximumWeight, (int weight, int value)[] items)
    {
        var values = new int[maximumWeight + 1];

        foreach (var item in items)
        {
            for (var weight = maximumWeight; weight >= item.weight; weight--)
            {
                values[weight] = Math.Max(values[weight], values[weight - item.weight] + item.value);
            }
        }

        return values[maximumWeight];
    }
}