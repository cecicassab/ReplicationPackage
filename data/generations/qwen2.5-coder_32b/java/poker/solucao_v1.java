import java.util.*;

class Poker {

    private List<String> hand;
    private Map<String, Integer> rankMap;

    Poker(List<String> hand) {
        this.hand = hand;
        this.rankMap = new HashMap<>();
        String[] ranks = {"2", "3", "4", "5", "6", "7", "8", "9", "T", "J", "Q", "K", "A"};
        for (int i = 0; i < ranks.length; i++) {
            rankMap.put(ranks[i], i);
        }
    }

    List<String> getBestHands() {
        List<List<String>> hands = new ArrayList<>();
        hands.add(hand);
        return evaluateHands(hands);
    }

    private List<String> evaluateHands(List<List<String>> hands) {
        List<Hand> evaluatedHands = new ArrayList<>();
        for (List<String> hand : hands) {
            evaluatedHands.add(new Hand(hand));
        }
        evaluatedHands.sort(Collections.reverseOrder());
        int bestRank = evaluatedHands.get(0).rank;
        List<String> bestHands = new ArrayList<>();
        for (Hand h : evaluatedHands) {
            if (h.rank == bestRank) {
                bestHands.add(String.join(" ", h.cards));
            }
        }
        return bestHands;
    }

    private class Hand implements Comparable<Hand> {
        List<String> cards;
        int rank;
        Map<String, Integer> cardCount;
        Map<String, Integer> suitCount;

        Hand(List<String> cards) {
            this.cards = cards;
            this.cardCount = new HashMap<>();
            this.suitCount = new HashMap<>();
            for (String card : cards) {
                String rank = card.substring(0, 1);
                String suit = card.substring(1, 2);
                cardCount.put(rank, cardCount.getOrDefault(rank, 0) + 1);
                suitCount.put(suit, suitCount.getOrDefault(suit, 0) + 1);
            }
            this.rank = evaluateRank();
        }

        private int evaluateRank() {
            boolean isFlush = suitCount.size() == 1;
            List<Integer> sortedRanks = cardCount.keySet().stream()
                    .map(rankMap::get)
                    .sorted()
                    .collect(Collectors.toList());
            boolean isStraight = isStraight(sortedRanks);

            if (isStraight && isFlush) {
                return 8; // Straight Flush
            }
            if (cardCount.containsValue(4)) {
                return 7; // Four of a Kind
            }
            if (cardCount.containsValue(3) && cardCount.containsValue(2)) {
                return 6; // Full House
            }
            if (isFlush) {
                return 5; // Flush
            }
            if (isStraight) {
                return 4; // Straight
            }
            if (cardCount.containsValue(3)) {
                return 3; // Three of a Kind
            }
            if (Collections.frequency(cardCount.values(), 2) == 2) {
                return 2; // Two Pair
            }
            if (cardCount.containsValue(2)) {
                return 1; // One Pair
            }
            return 0; // High Card
        }

        private boolean isStraight(List<Integer> ranks) {
            if (ranks.size() != 5) return false;
            for (int i = 1; i < ranks.size(); i++) {
                if (ranks.get(i) != ranks.get(i - 1) + 1) {
                    return false;
                }
            }
            return true;
        }

        @Override
        public int compareTo(Hand other) {
            if (this.rank != other.rank) {
                return Integer.compare(this.rank, other.rank);
            }
            List<Integer> thisRanks = cardCount.keySet().stream()
                    .map(rankMap::get)
                    .sorted(Collections.reverseOrder())
                    .collect(Collectors.toList());
            List<Integer> otherRanks = other.cardCount.keySet().stream()
                    .map(rankMap::get)
                    .sorted(Collections.reverseOrder())
                    .collect(Collectors.toList());
            return compareRanks(thisRanks, otherRanks);
        }

        private int compareRanks(List<Integer> thisRanks, List<Integer> otherRanks) {
            for (int i = 0; i < thisRanks.size(); i++) {
                int comparison = Integer.compare(thisRanks.get(i), otherRanks.get(i));
                if (comparison != 0) {
                    return comparison;
                }
            }
            return 0;
        }
    }
}