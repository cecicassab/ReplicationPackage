import java.util.*;

class Poker {

    private List<String> hand;

    Poker(List<String> hand) {
        this.hand = hand;
    }

    List<String> getBestHands() {
        // Sort the hand by rank and suit
        hand.sort((a, b) -> {
            int rankA = getRank(a);
            int rankB = getRank(b);
            if (rankA != rankB) {
                return Integer.compare(rankB, rankA);
            }
            return a.charAt(1) - b.charAt(1);
        });

        // Check for different poker hands
        if (isRoyalFlush(hand)) {
            return Arrays.asList("Royal Flush");
        } else if (isStraightFlush(hand)) {
            return Arrays.asList("Straight Flush");
        } else if (isFourOfAKind(hand)) {
            return Arrays.asList("Four of a Kind");
        } else if (isFullHouse(hand)) {
            return Arrays.asList("Full House");
        } else if (isFlush(hand)) {
            return Arrays.asList("Flush");
        } else if (isStraight(hand)) {
            return Arrays.asList("Straight");
        } else if (isThreeOfAKind(hand)) {
            return Arrays.asList("Three of a Kind");
        } else if (isTwoPair(hand)) {
            return Arrays.asList("Two Pair");
        } else if (isOnePair(hand)) {
            return Arrays.asList("One Pair");
        } else {
            return Arrays.asList("High Card");
        }
    }

    private boolean isRoyalFlush(List<String> hand) {
        return isFlush(hand) && getRank(hand.get(0)) == 14 && getRank(hand.get(1)) == 13;
    }

    private boolean isStraightFlush(List<String> hand) {
        return isFlush(hand) && isStraight(hand);
    }

    private boolean isFourOfAKind(List<String> hand) {
        return getRank(hand.get(0)) == getRank(hand.get(1)) && getRank(hand.get(1)) == getRank(hand.get(2)) && getRank(hand.get(2)) == getRank(hand.get(3));
    }

    private boolean isFullHouse(List<String> hand) {
        return (getRank(hand.get(0)) == getRank(hand.get(1)) && getRank(hand.get(1)) == getRank(hand.get(2)) && getRank(hand.get(3)) == getRank(hand.get(4))) ||
               (getRank(hand.get(0)) == getRank(hand.get(1)) && getRank(hand.get(2)) == getRank(hand.get(3)) && getRank(hand.get(3)) == getRank(hand.get(4)));
    }

    private boolean isFlush(List<String> hand) {
        char suit = hand.get(0).charAt(1);
        for (String card : hand) {
            if (card.charAt(1) != suit) {
                return false;
            }
        }
        return true;
    }

    private boolean isStraight(List<String> hand) {
        for (int i = 0; i < hand.size() - 1; i++) {
            if (getRank(hand.get(i)) - getRank(hand.get(i + 1)) != 1) {
                return false;
            }
        }
        return true;
    }

    private boolean isThreeOfAKind(List<String> hand) {
        return (getRank(hand.get(0)) == getRank(hand.get(1)) && getRank(hand.get(1)) == getRank(hand.get(2))) ||
               (getRank(hand.get(1)) == getRank(hand.get(2)) && getRank(hand.get(2)) == getRank(hand.get(3))) ||
               (getRank(hand.get(2)) == getRank(hand.get(3)) && getRank(hand.get(3)) == getRank(hand.get(4)));
    }

    private boolean isTwoPair(List<String> hand) {
        return (getRank(hand.get(0)) == getRank(hand.get(1)) && getRank(hand.get(2)) == getRank(hand.get(3))) ||
               (getRank(hand.get(0)) == getRank(hand.get(1)) && getRank(hand.get(3)) == getRank(hand.get(4))) ||
               (getRank(hand.get(1)) == getRank(hand.get(2)) && getRank(hand.get(3)) == getRank(hand.get(4)));
    }

    private boolean isOnePair(List<String> hand) {
        for (int i = 0; i < hand.size() - 1; i++) {
            if (getRank(hand.get(i)) == getRank(hand.get(i + 1))) {
                return true;
            }
        }
        return false;
    }

    private int getRank(String card) {
        char rank = card.charAt(0);
        if (rank >= '2' && rank <= '9') {
            return rank - '0';
        } else if (rank == 'T') {
            return 10;
        } else if (rank == 'J') {
            return 11;
        } else if (rank == 'Q') {
            return 12;
        } else if (rank == 'K') {
            return 13;
        } else {
            return 14; // Ace
        }
    }
}