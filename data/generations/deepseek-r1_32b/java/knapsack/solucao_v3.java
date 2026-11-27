import java.util.List;
import java.util.Arrays;
import java.util.ArrayList;

class Knapsack {

    int maximumValue(int maximumWeight, List<Item> items) {
        int sumZero = 0;
        ArrayList<Item> positiveWeightItems = new ArrayList<>();
        for (Item item : items) {
            if (item.weight == 0) {
                sumZero += item.value;
            } else {
                positiveWeightItems.add(item);
            }
        }
        int[] dp = new int[maximumWeight + 1];
        Arrays.fill(dp, 0);
        for (Item item : positiveWeightItems) {
            int weight = item.weight;
            int value = item.value;
            for (int w = maximumWeight; w >= weight; w--) {
                if (dp[w - weight] + value > dp[w]) {
                    dp[w] = dp[w - weight] + value;
                }
            }
        }
        return dp[maximumWeight] + sumZero;
    }
}