import java.util.List;

class Knapsack {

    int maximumValue(int maximumWeight, List<Item> items) {
        int n = items.size();
        int[][] dp = new int[n + 1][maximumWeight + 1];

        for (int i = 0; i <= n; i++) {
            for (int j = 0; j <= maximumWeight; j++) {
                if (i == 0 || j == 0) {
                    dp[i][j] = 0;
                } else if (items.get(i - 1).weight <= j) {
                    dp[i][j] = Math.max(items.get(i - 1).value + dp[i - 1][j - items.get(i - 1).weight], dp[i - 1][j]);
                } else {
                    dp[i][j] = dp[i - 1][j];
                }
            }
        }

        return dp[n][maximumWeight];
    }

}

class Item {
    int weight;
    int value;

    public Item(int weight, int value) {
        this.weight = weight;
        this.value = value;
    }
}