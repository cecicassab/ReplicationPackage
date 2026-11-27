import java.util.*;
import java.util.stream.Collectors;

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
        return hand.stream()
                .map(this::evaluateHand)
                .sorted(Comparator.reverseOrder())
                .map(Map.Entry::getKey)
                .limit(1)
                .collect(Collectors.toList());
    }

    private Map.Entry<String, Integer> evaluateHand(String hand) {
        String[] cards = hand.split(" ");
        int[] ranks = new int[5];
        int[] suits = new int[4];
        for (int i = 0; i < 5; i++) {
            String rank = cards[i].substring(0, 1);
            String suit = cards[i].substring(1, 2);
            ranks[i] = rankMap.get(rank);
            suits["CDHS".indexOf(suit)]++;
        }
        Arrays.sort(ranks);

        boolean isStraight = isStraight(ranks);
        boolean isFlush = isFlush(suits);

        if (isStraight && isFlush && ranks[4] == 12) return Map.entry(hand, 10); // Royal Flush
        if (isStraight && isFlush) return Map.entry(hand, 9); // Straight Flush
        if (isFourOfAKind(ranks)) return Map.entry(hand, 8); // Four of a Kind
        if (isFullHouse(ranks)) return Map.entry(hand, 7); // Full House
        if (isFlush) return Map.entry(hand, 6); // Flush
        if (isStraight) return Map.entry(hand, 5); // Straight
        if (isThreeOfAKind(ranks)) return Map.entry(hand, 4); // Three of a Kind
        if (isTwoPair(ranks)) return Map.entry(hand, 3); // Two Pair
        if (isOnePair(ranks)) return Map.entry(hand, 2); // One Pair
        return Map.entry(hand, 1); // High Card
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

    private boolean isFlush(int[] suits) {
        for (int suit : suits) {
            if (suit == 5) return true;
        }
        return false;
    }

    private boolean isFourOfAKind(int[] ranks) {
        return ranks[0] == ranks[3] || ranks[1] == ranks[4];
    }

    private boolean isFullHouse(int[] ranks) {
        return (ranks[0] == ranks[2] && ranks[3] == ranks[4]) || (ranks[0] == ranks[1] && ranks[2] == ranks[4]);
    }

    private boolean isThreeOfAKind(int[] ranks) {
        return ranks[0] == ranks[2] || ranks[1] == ranks[3] || ranks[2] == ranks[4];
    }

    private boolean isTwoPair(int[] ranks) {
        return (ranks[0] == ranks[1] && ranks[2] == ranks[3]) ||
               (ranks[0] == ranks[1] && ranks[3] == ranks[4]) ||
               (ranks[1] == ranks[2] && ranks[3] == ranks[4]);
    }

    private boolean isOnePair(int[] ranks) {
        return ranks[0] == ranks[1] || ranks[1] == ranks[2] || ranks[2] == ranks[3] || ranks[3] == ranks[4];
    }
}