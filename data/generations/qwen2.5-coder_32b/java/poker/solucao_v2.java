import java.util.*;
import java.util.stream.Collectors;

class Poker {

    private List<String> hand;
    private Map<String, Integer> rankMap = Map.of(
        "2", 2, "3", 3, "4", 4, "5", 5, "6", 6, "7", 7, "8", 8, "9", 9, "T", 10, "J", 11, "Q", 12, "K", 13, "A", 14
    );

    Poker(List<String> hand) {
        this.hand = hand;
    }

    List<String> getBestHands() {
        List<List<String>> hands = Arrays.asList(hand);
        return hands.stream()
            .max(Comparator.comparingInt(Poker::handValue))
            .orElse(Collections.emptyList());
    }

    private int handValue(List<String> hand) {
        List<Integer> ranks = hand.stream()
            .map(card -> rankMap.get(card.substring(0, 1)))
            .sorted()
            .collect(Collectors.toList());
        boolean isFlush = hand.stream().map(card -> card.substring(1)).distinct().count() == 1;
        boolean isStraight = isStraight(ranks);
        int ofAKind = ofAKind(ranks);
        int fullHouse = fullHouse(ranks);
        int twoPair = twoPair(ranks);
        int onePair = onePair(ranks);

        if (isStraight && isFlush && ranks.get(4) == 14) return 10; // Royal Flush
        if (isStraight && isFlush) return 9; // Straight Flush
        if (ofAKind == 4) return 8; // Four of a Kind
        if (fullHouse > 0) return 7; // Full House
        if (isFlush) return 6; // Flush
        if (isStraight) return 5; // Straight
        if (ofAKind == 3) return 4; // Three of a Kind
        if (twoPair > 0) return 3; // Two Pair
        if (onePair > 0) return 2; // One Pair
        return 1; // High Card
    }

    private boolean isStraight(List<Integer> ranks) {
        for (int i = 0; i < ranks.size() - 1; i++) {
            if (ranks.get(i) + 1 != ranks.get(i + 1)) {
                if (ranks.get(0) == 2 && ranks.get(4) == 14) {
                    return ranks.subList(1, 4).equals(Arrays.asList(3, 4, 5));
                }
                return false;
            }
        }
        return true;
    }

    private int ofAKind(List<Integer> ranks) {
        return ranks.stream()
            .collect(Collectors.groupingBy(e -> e, Collectors.counting()))
            .values()
            .stream()
            .max(Long::compareTo)
            .orElse(0L)
            .intValue();
    }

    private int fullHouse(List<Integer> ranks) {
        Map<Integer, Long> rankCounts = ranks.stream()
            .collect(Collectors.groupingBy(e -> e, Collectors.counting()));
        long threeOfAKind = rankCounts.values().stream().filter(count -> count == 3).count();
        long pair = rankCounts.values().stream().filter(count -> count == 2).count();
        return (threeOfAKind == 1 && pair == 1) ? 1 : 0;
    }

    private int twoPair(List<Integer> ranks) {
        long pairCount = ranks.stream()
            .collect(Collectors.groupingBy(e -> e, Collectors.counting()))
            .values()
            .stream()
            .filter(count -> count == 2)
            .count();
        return (pairCount == 2) ? 1 : 0;
    }

    private int onePair(List<Integer> ranks) {
        long pairCount = ranks.stream()
            .collect(Collectors.groupingBy(e -> e, Collectors.counting()))
            .values()
            .stream()
            .filter(count -> count == 2)
            .count();
        return (pairCount == 1) ? 1 : 0;
    }
}