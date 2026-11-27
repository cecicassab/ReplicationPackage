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
        boolean hasStraight = false;
        boolean hasFlush = true;
        boolean hasRoyalFlush = true;
        boolean hasStraightFlush = false;
        boolean hasFourOfAKind = false;
        boolean hasFullHouse = false;
        boolean hasThreeOfAKind = false;
        boolean hasTwoPair = false;
        boolean hasPair = false;

        for (String card : hand) {
            char rankChar = card.charAt(0);
            char suitChar = card.charAt(1);
            int rank = getRankValue(rankChar);
            ranks[rank]++;
            suits[suitChar - 'C']++;

            if (rank == 12) {
                hasRoyalFlush = false;
            }
        }

        for (int i = 0; i < 4; i++) {
            if (suits[i] != 5) {
                hasFlush = false;
                hasRoyalFlush = false;
                hasStraightFlush = false;
            }
        }

        for (int i = 0; i < 9; i++) {
            if (ranks[i] > 0 && ranks[i + 1] > 0 && ranks[i + 2] > 0 && ranks[i + 3] > 0 && ranks[i + 4] > 0) {
                hasStraight = true;
                if (hasFlush) {
                    hasStraightFlush = true;
                }
            }
        }

        for (int i = 0; i < 13; i++) {
            if (ranks[i] == 4) {
                hasFourOfAKind = true;
            } else if (ranks[i] == 3) {
                hasThreeOfAKind = true;
            } else if (ranks[i] == 2) {
                if (hasPair) {
                    hasTwoPair = true;
                } else {
                    hasPair = true;
                }
            }
        }

        if (hasFourOfAKind) {
            bestHands.add("Four of a Kind");
        } else if (hasFullHouse) {
            bestHands.add("Full House");
        } else if (hasFlush && hasRoyalFlush) {
            bestHands.add("Royal Flush");
        } else if (hasStraightFlush) {
            bestHands.add("Straight Flush");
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

    private int getRankValue(char rankChar) {
        switch (rankChar) {
            case '2': return 0;
            case '3': return 1;
            case '4': return 2;
            case '5': return 3;
            case '6': return 4;
            case '7': return 5;
            case '8': return 6;
            case '9': return 7;
            case 'T': return 8;
            case 'J': return 9;
            case 'Q': return 10;
            case 'K': return 11;
            case 'A': return 12;
            default: return -1;
        }
    }
}