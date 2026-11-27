import java.util.*;

class Poker {

    private List<String> hand;

    Poker(List<String> hand) {
        this.hand = hand;
    }

    List<String> getBestHands() {
        List<String> bestHands = new ArrayList<>();
        int[] ranks = new int[13];
        int[] suits = new int[4];
        boolean hasPair = false;
        boolean hasTwoPair = false;
        boolean hasThreeOfAKind = false;
        boolean hasFourOfAKind = false;
        boolean hasFlush = true;
        boolean hasStraight = false;
        boolean hasStraightFlush = false;
        boolean hasRoyalFlush = false;

        for (String card : hand) {
            char rankChar = card.charAt(0);
            char suitChar = card.charAt(1);

            int rank = 0;
            if (rankChar >= '2' && rankChar <= '9') {
                rank = rankChar - '2';
            } else if (rankChar == 'T') {
                rank = 8;
            } else if (rankChar == 'J') {
                rank = 9;
            } else if (rankChar == 'Q') {
                rank = 10;
            } else if (rankChar == 'K') {
                rank = 11;
            } else if (rankChar == 'A') {
                rank = 12;
            }

            int suit = 0;
            if (suitChar == 'C') {
                suit = 0;
            } else if (suitChar == 'D') {
                suit = 1;
            } else if (suitChar == 'H') {
                suit = 2;
            } else if (suitChar == 'S') {
                suit = 3;
            }

            ranks[rank]++;
            suits[suit]++;

            if (ranks[rank] == 2) {
                if (hasPair) {
                    hasTwoPair = true;
                } else {
                    hasPair = true;
                }
            } else if (ranks[rank] == 3) {
                hasThreeOfAKind = true;
            } else if (ranks[rank] == 4) {
                hasFourOfAKind = true;
            }

            if (suits[suit] != hand.size()) {
                hasFlush = false;
            }
        }

        for (int i = 0; i < 9; i++) {
            if (ranks[i] > 0 && ranks[i + 1] > 0 && ranks[i + 2] > 0 && ranks[i + 3] > 0 && ranks[i + 4] > 0) {
                hasStraight = true;
                break;
            }
        }

        if (hasStraight && hasFlush) {
            hasStraightFlush = true;
            if (ranks[12] > 0 && ranks[0] > 0 && ranks[1] > 0 && ranks[2] > 0 && ranks[3] > 0) {
                hasRoyalFlush = true;
            }
        }

        if (hasRoyalFlush) {
            bestHands.add("Royal Flush");
        } else if (hasStraightFlush) {
            bestHands.add("Straight Flush");
        } else if (hasFourOfAKind) {
            bestHands.add("Four of a Kind");
        } else if (hasFullHouse(hasThreeOfAKind, hasPair)) {
            bestHands.add("Full House");
        } else if (hasFlush) {
            bestHands.add("Flush");
        } else if (hasStraight) {
            bestHands.add("Straight");
        } else if (hasThreeOfAKind) {
            bestHands.add("Three of a Kind");
        } else if (hasTwoPair) {
            bestHands.add("Two Pair");
        } else if (hasPair) {
            bestHands.add("Pair");
        } else {
            bestHands.add("High Card");
        }

        return bestHands;
    }

    private boolean hasFullHouse(boolean hasThreeOfAKind, boolean hasPair) {
        return hasThreeOfAKind && hasPair;
    }
}