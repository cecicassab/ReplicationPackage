import java.util.*;
import java.util.stream.Collectors;

class Poker {

    private List<String> hand;
    private List<String> bestHands;

    Poker(List<String> hand) {
        this.hand = hand;
        this.bestHands = new ArrayList<>();
        evaluateHands();
    }

    private void evaluateHands() {
        List<String> sortedHand = hand.stream()
                .map(this::rankCard)
                .sorted(Comparator.comparingInt((Map.Entry<String, Integer> e) -> -e.getValue()))
                .map(Map.Entry::getKey)
                .collect(Collectors.toList());

        List<String> ranks = sortedHand.stream()
                .map(this::getRank)
                .collect(Collectors.toList());

        List<String> suits = sortedHand.stream()
                .map(this::getSuit)
                .collect(Collectors.toList());

        if (isRoyalFlush(ranks, suits)) {
            bestHands.add("Royal Flush");
        } else if (isStraightFlush(ranks, suits)) {
            bestHands.add("Straight Flush");
        } else if (isFourOfAKind(ranks)) {
            bestHands.add("Four of a Kind");
        } else if (isFullHouse(ranks)) {
            bestHands.add("Full House");
        } else if (isFlush(suits)) {
            bestHands.add("Flush");
        } else if (isStraight(ranks)) {
            bestHands.add("Straight");
        } else if (isThreeOfAKind(ranks)) {
            bestHands.add("Three of a Kind");
        } else if (isTwoPair(ranks)) {
            bestHands.add("Two Pair");
        } else if (isOnePair(ranks)) {
            bestHands.add("One Pair");
        } else {
            bestHands.add("High Card");
        }
    }

    private boolean isRoyalFlush(List<String> ranks, List<String> suits) {
        return isFlush(suits) && ranks.contains("10") && ranks.contains("J") && ranks.contains("Q") && ranks.contains("K") && ranks.contains("A");
    }

    private boolean isStraightFlush(List<String> ranks, List<String> suits) {
        return isFlush(suits) && isStraight(ranks);
    }

    private boolean isFourOfAKind(List<String> ranks) {
        Map<String, Long> rankCounts = ranks.stream().collect(Collectors.groupingBy(e -> e, Collectors.counting()));
        return rankCounts.values().stream().anyMatch(count -> count == 4);
    }

    private boolean isFullHouse(List<String> ranks) {
        Map<String, Long> rankCounts = ranks.stream().collect(Collectors.groupingBy(e -> e, Collectors.counting()));
        return rankCounts.values().stream().anyMatch(count -> count == 3) && rankCounts.values().stream().anyMatch(count -> count == 2);
    }

    private boolean isFlush(List<String> suits) {
        return new HashSet<>(suits).size() == 1;
    }

    private boolean isStraight(List<String> ranks) {
        List<Integer> rankValues = ranks.stream().map(this::getRankValue).collect(Collectors.toList());
        Collections.sort(rankValues);
        for (int i = 0; i < rankValues.size() - 1; i++) {
            if (rankValues.get(i + 1) - rankValues.get(i) != 1) {
                return false;
            }
        }
        return true;
    }

    private boolean isThreeOfAKind(List<String> ranks) {
        Map<String, Long> rankCounts = ranks.stream().collect(Collectors.groupingBy(e -> e, Collectors.counting()));
        return rankCounts.values().stream().anyMatch(count -> count == 3);
    }

    private boolean isTwoPair(List<String> ranks) {
        Map<String, Long> rankCounts = ranks.stream().collect(Collectors.groupingBy(e -> e, Collectors.counting()));
        return rankCounts.values().stream().filter(count -> count == 2).count() == 2;
    }

    private boolean isOnePair(List<String> ranks) {
        Map<String, Long> rankCounts = ranks.stream().collect(Collectors.groupingBy(e -> e, Collectors.counting()));
        return rankCounts.values().stream().anyMatch(count -> count == 2);
    }

    private String rankCard(String card) {
        String rank = card.substring(0, card.length() - 1);
        String suit = card.substring(card.length() - 1);
        return rank + "-" + suit;
    }

    private String getRank(String card) {
        return card.substring(0, card.length() - 1);
    }

    private String getSuit(String card) {
        return card.substring(card.length() - 1);
    }

    private int getRankValue(String rank) {
        switch (rank) {
            case "2": return 2;
            case "3": return 3;
            case "4": return 4;
            case "5": return 5;
            case "6": return 6;
            case "7": return 7;
            case "8": return 8;
            case "9": return 9;
            case "10": return 10;
            case "J": return 11;
            case "Q": return 12;
            case "K": return 13;
            case "A": return 14;
            default: return 0;
        }
    }

    List<String> getBestHands() {
        return bestHands;
    }

}