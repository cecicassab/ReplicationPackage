import java.util.List;

class Knapsack {

    int maximumValue(int maximumWeight, List<Item> items) {
        int[][] dp = new int[items.size() + 1][maximumWeight + 1];

        for (int i = 1; i <= items.size(); i++) {
            for (int w = 1; w <= maximumWeight; w++) {
                if (items.get(i - 1).weight <= w) {
                    dp[i][w] = Math.max(
                            items.get(i - 1).value + dp[i - 1][w - items.get(i - 1).weight],
                            dp[i - 1][w]
                    );
                } else {
                    dp[i][w] = dp[i - 1][w];
                }
            }
        }

        return dp[items.size()][maximumWeight];
    }
}