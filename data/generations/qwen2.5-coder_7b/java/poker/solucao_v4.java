import java.util.*;
import java.util.stream.Collectors;

class Poker {
    private List<String> hand;

    Poker(List<String> hand) {
        this.hand = hand;
    }

    List<String> getBestHands() {
        List<String> bestHands = new ArrayList<>();
        List<String> sortedHand = hand.stream().sorted().collect(Collectors.toList());
        List<String> uniqueCards = new ArrayList<>();
        for (String card : sortedHand) {
            if (!uniqueCards.contains(card)) {
                uniqueCards.add(card);
            }
        }
        if (uniqueCards.size() == 5) {
            if (isStraightFlush(sortedHand)) {
                bestHands.add("Straight Flush");
            } else if (isFourOfAKind(sortedHand)) {
                bestHands.add("Four of a Kind");
            } else if (isFullHouse(sortedHand)) {
                bestHands.add("Full House");
            } else if (isFlush(sortedHand)) {
                bestHands.add("Flush");
            } else if (isStraight(sortedHand)) {
                bestHands.add("Straight");
            } else if (isThreeOfAKind(sortedHand)) {
                bestHands.add("Three of a Kind");
            } else if (isTwoPair(sortedHand)) {
                bestHands.add("Two Pair");
            } else if (isOnePair(sortedHand)) {
                bestHands.add("One Pair");
            } else {
                bestHands.add("High Card");
            }
        }
        return bestHands;
    }

    private boolean isStraightFlush(List<String> hand) {
        return isFlush(hand) && isStraight(hand);
    }

    private boolean isFourOfAKind(List<String> hand) {
        Map<String, Integer> cardCount = new HashMap<>();
        for (String card : hand) {
            cardCount.put(card, cardCount.getOrDefault(card, 0) + 1);
        }
        return cardCount.values().stream().anyMatch(count -> count == 4);
    }

    private boolean isFullHouse(List<String> hand) {
        Map<String, Integer> cardCount = new HashMap<>();
        for (String card : hand) {
            cardCount.put(card, cardCount.getOrDefault(card, 0) + 1);
        }
        List<Integer> counts = new ArrayList<>(cardCount.values());
        return (counts.contains(3) && counts.contains(2));
    }

    private boolean isFlush(List<String> hand) {
        return hand.stream().allMatch(card -> card.charAt(1) == hand.get(0).charAt(1));
    }

    private boolean isStraight(List<String> hand) {
        List<Integer> ranks = hand.stream().map(this::getRank).collect(Collectors.toList());
        Collections.sort(ranks);
        for (int i = 0; i < ranks.size() - 1; i++) {
            if (ranks.get(i) + 1 != ranks.get(i + 1)) {
                return false;
            }
        }
        return true;
    }

    private boolean isThreeOfAKind(List<String> hand) {
        Map<String, Integer> cardCount = new HashMap<>();
        for (String card : hand) {
            cardCount.put(card, cardCount.getOrDefault(card, 0) + 1);
        }
        return cardCount.values().stream().anyMatch(count -> count == 3);
    }

    private boolean isTwoPair(List<String> hand) {
        Map<String, Integer> cardCount = new HashMap<>();
        for (String card : hand) {
            cardCount.put(card, cardCount.getOrDefault(card, 0) + 1);
        }
        List<Integer> counts = new ArrayList<>(cardCount.values());
        return counts.stream().filter(count -> count == 2).count() == 2;
    }

    private boolean isOnePair(List<String> hand) {
        Map<String, Integer> cardCount = new HashMap<>();
        for (String card : hand) {
            cardCount.put(card, cardCount.getOrDefault(card, 0) + 1);
        }
        return cardCount.values().stream().anyMatch(count -> count == 2);
    }

    private int getRank(String card) {
        char rankChar = card.charAt(0);
        if (rankChar == 'T') return 10;
        if (rankChar == 'J') return 11;
        if (rankChar == 'Q') return 12;
        if (rankChar == 'K') return 13;
        if (rankChar == 'A') return 14;
        return rankChar - '2';
    }
}