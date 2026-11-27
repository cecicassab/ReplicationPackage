import java.util.*;

class Poker {

    private List<String> hand;
    private Map<String, Integer> rankMap = new HashMap<>();

    Poker(List<String> hand) {
        this.hand = hand;
        initializeRankMap();
    }

    private void initializeRankMap() {
        String[] ranks = {"2", "3", "4", "5", "6", "7", "8", "9", "T", "J", "Q", "K", "A"};
        for (int i = 0; i < ranks.length; i++) {
            rankMap.put(ranks[i], i);
        }
    }

    List<String> getBestHands() {
        return hand;
    }

    private int[] evaluateHand(String hand) {
        String[] cards = hand.split(" ");
        int[] ranks = new int[5];
        boolean[] suits = new boolean[4];
        for (int i = 0; i < 5; i++) {
            char rankChar = cards[i].charAt(0);
            char suitChar = cards[i].charAt(1);
            ranks[i] = rankMap.get(String.valueOf(rankChar));
            suits[suitChar == 'C' ? 0 : suitChar == 'D' ? 1 : suitChar == 'H' ? 2 : 3] = true;
        }
        Arrays.sort(ranks);

        boolean isStraight = isStraight(ranks);
        boolean isFlush = isFlush(suits);
        int[] rankCounts = getRankCounts(ranks);
        int[] rankValues = getRankValues(rankCounts);

        if (isStraight && isFlush && ranks[4] == 12) return new int[]{10}; // Royal Flush
        if (isStraight && isFlush) return new int[]{9, ranks[4]}; // Straight Flush
        if (rankCounts[4] == 4) return new int[]{8, rankValues[0]}; // Four of a Kind
        if (rankCounts[3] == 3 && rankCounts[2] == 2) return new int[]{7, rankValues[0], rankValues[1]}; // Full House
        if (isFlush) return new int[]{6, ranks[4], ranks[3], ranks[2], ranks[1], ranks[0]}; // Flush
        if (isStraight) return new int[]{5, ranks[4]}; // Straight
        if (rankCounts[3] == 3) return new int[]{4, rankValues[0], ranks[4], ranks[3], ranks[2]}; // Three of a Kind
        if (rankCounts[2] == 2 && rankCounts[1] == 2) return new int[]{3, rankValues[0], rankValues[1], ranks[4]}; // Two Pair
        if (rankCounts[2] == 2) return new int[]{2, rankValues[0], ranks[4], ranks[3], ranks[2]}; // One Pair
        return new int[]{1, ranks[4], ranks[3], ranks[2], ranks[1], ranks[0]}; // High Card
    }

    private boolean isStraight(int[] ranks) {
        for (int i = 1; i < 5; i++) {
            if (ranks[i] != ranks[i - 1] + 1) {
                if (ranks[0] == 0 && ranks[1] == 9 && ranks[2] == 10 && ranks[3] == 11 && ranks[4] == 12) {
                    return true; // Ace-low straight
                }
                return false;
            }
        }
        return true;
    }

    private boolean isFlush(boolean[] suits) {
        for (boolean suit : suits) {
            if (suit) {
                int count = 0;
                for (boolean s : suits) {
                    if (s) count++;
                }
                return count == 5;
            }
        }
        return false;
    }

    private int[] getRankCounts(int[] ranks) {
        int[] counts = new int[5];
        for (int rank : ranks) {
            int count = 1;
            for (int r : ranks) {
                if (r == rank) count++;
            }
            counts[count - 1]++;
        }
        return counts;
    }

    private int[] getRankValues(int[] rankCounts) {
        List<Integer> values = new ArrayList<>();
        for (int i = 4; i >= 0; i--) {
            if (rankCounts[i] > 0) {
                for (int j = 0; j < 5; j++) {
                    if (rankCounts[j] == i + 1) {
                        values.add(j);
                    }
                }
            }
        }
        return values.stream().mapToInt(Integer::intValue).toArray();
    }
}