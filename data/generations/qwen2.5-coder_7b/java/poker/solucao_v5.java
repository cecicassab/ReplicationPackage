import java.util.*;
import java.util.stream.Collectors;

class Poker {
    private List<String> hand;

    Poker(List<String> hand) {
        this.hand = hand;
    }

    List<String> getBestHands() {
        List<String> hands = new ArrayList<>();
        hands.add("Straight Flush");
        hands.add("Four of a Kind");
        hands.add("Full House");
        hands.add("Flush");
        hands.add("Straight");
        hands.add("Three of a Kind");
        hands.add("Two Pair");
        hands.add("One Pair");
        hands.add("High Card");

        for (String handType : hands) {
            if (isHandType(handType)) {
                return Collections.singletonList(handType);
            }
        }

        return Collections.singletonList("High Card");
    }

    private boolean isHandType(String handType) {
        switch (handType) {
            case "Straight Flush":
                return isStraightFlush();
            case "Four of a Kind":
                return isFourOfAKind();
            case "Full House":
                return isFullHouse();
            case "Flush":
                return isFlush();
            case "Straight":
                return isStraight();
            case "Three of a Kind":
                return isThreeOfAKind();
            case "Two Pair":
                return isTwoPair();
            case "One Pair":
                return isOnePair();
            default:
                return isHighCard();
        }
    }

    private boolean isStraightFlush() {
        return isFlush() && isStraight();
    }

    private boolean isFourOfAKind() {
        Map<String, Integer> rankCounts = getRankCounts();
        return rankCounts.values().stream().anyMatch(count -> count == 4);
    }

    private boolean isFullHouse() {
        Map<String, Integer> rankCounts = getRankCounts();
        return rankCounts.values().stream().anyMatch(count -> count == 3) && rankCounts.values().stream().anyMatch(count -> count == 2);
    }

    private boolean isFlush() {
        Set<String> suits = hand.stream().map(card -> card.substring(card.length() - 1)).collect(Collectors.toSet());
        return suits.size() == 1;
    }

    private boolean isStraight() {
        List<Integer> ranks = hand.stream().map(this::getRankValue).sorted().collect(Collectors.toList());
        for (int i = 0; i < ranks.size() - 1; i++) {
            if (ranks.get(i) + 1 != ranks.get(i + 1)) {
                return false;
            }
        }
        return true;
    }

    private boolean isThreeOfAKind() {
        Map<String, Integer> rankCounts = getRankCounts();
        return rankCounts.values().stream().anyMatch(count -> count == 3);
    }

    private boolean isTwoPair() {
        Map<String, Integer> rankCounts = getRankCounts();
        return rankCounts.values().stream().filter(count -> count == 2).count() == 2;
    }

    private boolean isOnePair() {
        Map<String, Integer> rankCounts = getRankCounts();
        return rankCounts.values().stream().anyMatch(count -> count == 2);
    }

    private boolean isHighCard() {
        return true;
    }

    private Map<String, Integer> getRankCounts() {
        Map<String, Integer> rankCounts = new HashMap<>();
        for (String card : hand) {
            String rank = card.substring(0, card.length() - 1);
            rankCounts.put(rank, rankCounts.getOrDefault(rank, 0) + 1);
        }
        return rankCounts;
    }

    private int getRankValue(String rank) {
        switch (rank) {
            case "2":
                return 2;
            case "3":
                return 3;
            case "4":
                return 4;
            case "5":
                return 5;
            case "6":
                return 6;
            case "7":
                return 7;
            case "8":
                return 8;
            case "9":
                return 9;
            case "T":
                return 10;
            case "J":
                return 11;
            case "Q":
                return 12;
            case "K":
                return 13;
            case "A":
                return 14;
            default:
                throw new IllegalArgumentException("Invalid rank: " + rank);
        }
    }
}