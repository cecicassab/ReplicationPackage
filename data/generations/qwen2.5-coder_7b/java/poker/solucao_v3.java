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
                .sorted(Comparator.reverseOrder())
                .collect(Collectors.toList());

        List<String> ranks = sortedHand.stream()
                .map(card -> card.split("_")[0])
                .collect(Collectors.toList());

        List<String> suits = sortedHand.stream()
                .map(card -> card.split("_")[1])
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
        return isStraightFlush(ranks, suits) && ranks.contains("10") && ranks.contains("J") && ranks.contains("Q") && ranks.contains("K") && ranks.contains("A");
    }

    private boolean isStraightFlush(List<String> ranks, List<String> suits) {
        return isFlush(suits) && isStraight(ranks);
    }

    private boolean isFourOfAKind(List<String> ranks) {
        return ranks.stream().filter(rank -> Collections.frequency(ranks, rank) == 4).count() == 1;
    }

    private boolean isFullHouse(List<String> ranks) {
        return ranks.stream().filter(rank -> Collections.frequency(ranks, rank) == 3).count() == 1 && ranks.stream().filter(rank -> Collections.frequency(ranks, rank) == 2).count() == 1;
    }

    private boolean isFlush(List<String> suits) {
        return new HashSet<>(suits).size() == 1;
    }

    private boolean isStraight(List<String> ranks) {
        List<Integer> rankValues = ranks.stream()
                .map(rank -> rank.equals("A") ? 14 : Integer.parseInt(rank))
                .sorted()
                .collect(Collectors.toList());

        for (int i = 0; i < rankValues.size() - 1; i++) {
            if (rankValues.get(i) + 1 != rankValues.get(i + 1)) {
                return false;
            }
        }

        return true;
    }

    private boolean isThreeOfAKind(List<String> ranks) {
        return ranks.stream().filter(rank -> Collections.frequency(ranks, rank) == 3).count() == 1;
    }

    private boolean isTwoPair(List<String> ranks) {
        return ranks.stream().filter(rank -> Collections.frequency(ranks, rank) == 2).count() == 2;
    }

    private boolean isOnePair(List<String> ranks) {
        return ranks.stream().filter(rank -> Collections.frequency(ranks, rank) == 2).count() == 1;
    }

    private String rankCard(String card) {
        String rank = card.split("_")[0];
        String suit = card.split("_")[1];
        int rankValue = rank.equals("A") ? 14 : Integer.parseInt(rank);
        return rankValue + "_" + suit;
    }

    List<String> getBestHands() {
        return bestHands;
    }

}