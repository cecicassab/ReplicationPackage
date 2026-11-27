import java.util.List;

class Knapsack {

    int maximumValue(int maximumWeight, List<Item> items) {
        if (maximumWeight == 0) return 0;
        
        int[] dp = new int[maximumWeight + 1];
        
        for (Item item : items) {
            int weight = item.weight;
            int value = item.value;
            
            for (int w = maximumWeight; w >= weight; w--) {
                if (w - weight >= 0) {
                    dp[w] = Math.max(dp[w], dp[w - weight] + value);
                }
            }
        }
        
        int maxVal = 0;
        for (int i = 0; i <= maximumWeight; i++) {
            if (dp[i] > maxVal) {
                maxVal = dp[i];
            }
        }
        
        return maxVal;
    }
}