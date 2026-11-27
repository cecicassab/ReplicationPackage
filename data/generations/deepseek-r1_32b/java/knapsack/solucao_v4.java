import java.util.List;

class Knapsack {

    int maximumValue(int maximumWeight, List<Item> items) {
        int[] dp = new int[maximumWeight + 1];
        for (Item item : items) {
            int weight = item.getWeight();
            int value = item.getValue();
            for (int w = maximumWeight; w >= weight; w--) {
                if (dp[w - weight] + value > dp[w]) {
                    dp[w] = dp[w - weight] + value;
                }
            }
        }
        return dp[maximumWeight];
    }
}