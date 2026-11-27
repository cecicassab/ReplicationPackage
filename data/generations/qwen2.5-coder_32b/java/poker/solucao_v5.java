import java.util.*;
import java.util.stream.Collectors;

class Poker {

    private List<String> hand;
    private Map<String, Integer> rankMap;

    Poker(List<String> hand) {
        this.hand = hand;
        this.rankMap = new HashMap<>();
        String ranks = "23456789TJQKA";
        for (int i = 0; i < ranks.length(); i++) {
            rankMap.put(String.valueOf(ranks.charAt(i)), i);
        }
    }

    List<String> getBestHands() {
        List<Hand> hands = new ArrayList<>();
        for (String h : hand) {
            hands.add(new Hand(h));
        }
        hands.sort(Comparator.comparingInt(Hand::getValue).reversed());
        int bestValue = hands.get(0).getValue();
        return hands.stream()
                .filter(h -> h.getValue() == bestValue)
                .map(Hand::toString)
                .collect(Collectors.toList());
    }

    private class Hand {
        private String hand;
        private int value;
        private Map<String, Long> rankCount;
        private Map<String, Long> suitCount;

        Hand(String hand) {
            this.hand = hand;
            this.rankCount = Arrays.stream(hand.split(" "))
                    .map(s -> s.substring(0, 1))
                    .collect(Collectors.groupingBy(e -> e, Collectors.counting()));
            this.suitCount = Arrays.stream(hand.split(" "))
                    .map(s -> s.substring(1, 2))
                    .collect(Collectors.groupingBy(e -> e, Collectors.counting()));
            this.value = evaluate();
        }

        int getValue() {
            return value;
        }

        @Override
        public String toString() {
            return hand;
        }

        private int evaluate() {
            boolean isFlush = suitCount.size() == 1;
            List<Integer> ranks = rankCount.keySet().stream()
                    .map(rankMap::get)
                    .sorted()
                    .collect(Collectors.toList());
            boolean isStraight = ranks.get(4) - ranks.get(0) == 4 && rankCount.size() == 5;
            if (isStraight && isFlush && ranks.get(4) == 12) return 10; // Royal Flush
            if (isStraight && isFlush) return 9; // Straight Flush
            if (rankCount.containsValue(4L)) return 8; // Four of a Kind
            if (rankCount.containsValue(3L) && rankCount.containsValue(2L)) return 7; // Full House
            if (isFlush) return 6; // Flush
            if (isStraight) return 5; // Straight
            if (rankCount.containsValue(3L)) return 4; // Three of a Kind
            if (rankCount.values().stream().filter(v -> v == 2L).count() == 2) return 3; // Two Pair
            if (rankCount.containsValue(2L)) return 2; // One Pair
            return 1; // High Card
        }
    }
}