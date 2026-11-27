import java.util.List;

class Knapsack {

    int maximumValue(int maximumWeight, List<Item> items) {
        int n = items.size();
        int[][] dp = new int[n + 1][maximumWeight + 1];

        for (int i = 1; i <= n; i++) {
            for (int j = 1; j <= maximumWeight; j++) {
                Item item = items.get(i - 1);
                if (item.weight > j) {
                    dp[i][j] = dp[i - 1][j];
                } else {
                    dp[i][j] = Math.max(dp[i - 1][j], dp[i - 1][j - item.weight] + item.value);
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