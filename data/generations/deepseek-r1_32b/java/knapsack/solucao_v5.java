import java.util.ArrayList;
import java.util.Arrays;
import java.util.List;

class Knapsack {

    int maximumValue(int maximumWeight, List<Item> items) {
        int sumZeroWeight = 0;
        List<Item> nonZeroItems = new ArrayList<>();
        for (Item item : items) {
            if (item.getWeight() == 0) {
                if (item.getValue() > 0) {
                    sumZeroWeight += item.getValue();
                }
            } else {
                nonZeroItems.add(item);
            }
        }

        int[] dp = new int[maximumWeight + 1];
        Arrays.fill(dp, 0);

        for (Item item : nonZeroItems) {
            int weight = item.getWeight();
            int value = item.getValue();
            for (int w = maximumWeight; w >= weight; w--) {
                if (dp[w - weight] + value > dp[w]) {
                    dp[w] = dp[w - weight] + value;
                }
            }
        }

        int maxVal = sumZeroWeight;
        for (int w = 0; w <= maximumWeight; w++) {
            if (dp[w] + sumZeroWeight > maxVal) {
                maxVal = dp[w] + sumZeroWeight;
            }
        }

        return maxVal;
    }
}