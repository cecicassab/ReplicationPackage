import java.util.List;

class Knapsack {

    int maximumValue(int maximumWeight, List<Item> items) {
        int n = items.size();
        int[][] dp = new int[n + 1][maximumWeight + 1];

        for (int i = 1; i <= n; i++) {
            int weight = items.get(i - 1).weight;
            int value = items.get(i - 1).value;
            for (int w = 0; w <= maximumWeight; w++) {
                if (weight <= w) {
                    dp[i][w] = Math.max(dp[i - 1][w], dp[i - 1][w - weight] + value);
                } else {
                    dp[i][w] = dp[i - 1][w];
                }
            }
        }

        return dp[n][maximumWeight];
    }

    static class Item {
        int weight;
        int value;

        Item(int weight, int value) {
            this.weight = weight;
            this.value = value;
        }
    }
}