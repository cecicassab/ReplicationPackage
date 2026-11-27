import java.util.*;
import java.util.stream.Collectors;

class Poker {

    private List<String> hand;

    Poker(List<String> hand) {
        this.hand = hand;
    }

    List<String> getBestHands() {
        List<String> sortedHands = new ArrayList<>(hand);
        Collections.sort(sortedHands, (a, b) -> {
            return getHandValue(b) - getHandValue(a);
        });

        List<String> bestHands = new ArrayList<>();
        int maxScore = getHandValue(sortedHands.get(0));
        for (String hand : sortedHands) {
            if (getHandValue(hand) == maxScore) {
                bestHands.add(hand);
            } else {
                break;
            }
        }

        return bestHands;
    }

    private int getHandValue(String hand) {
        String[] cards = hand.split(" ");
        Map<String, Integer> rankCount = new HashMap<>();
        for (String card : cards) {
            rankCount.put(card.charAt(0) + "", rankCount.getOrDefault(card.charAt(0) + "", 0) + 1);
        }

        int score = 0;
        boolean isFlush = true;
        boolean isStraight = true;
        int maxRank = 0;
        int minRank = 13;

        for (String card : cards) {
            char rank = card.charAt(0);
            int value = getCardValue(rank);
            maxRank = Math.max(maxRank, value);
            minRank = Math.min(minRank, value);
            if (value != maxRank - (cards.length - 1)) {
                isStraight = false;
            }
            if (rank != cards[0].charAt(0)) {
                isFlush = false;
            }
            score += rankCount.get(rank + "");
        }

        if (isFlush && isStraight) {
            score += 8000; // Straight Flush
        } else if (rankCount.containsValue(4)) {
            score += 7000; // Four of a Kind
        } else if (rankCount.containsValue(3) && rankCount.containsValue(2)) {
            score += 6000; // Full House
        } else if (isFlush) {
            score += 5000; // Flush
        } else if (isStraight) {
            score += 4000; // Straight
        } else if (rankCount.containsValue(3)) {
            score += 3000; // Three of a Kind
        } else if (rankCount.values().stream().filter(v -> v == 2).count() == 2) {
            score += 2000; // Two Pair
        } else if (rankCount.values().stream().filter(v -> v == 2).count() == 1) {
            score += 1000; // One Pair
        } else {
            score += maxRank * 100 + minRank; // High Card
        }

        return score;
    }

    private int getCardValue(char rank) {
        switch (rank) {
            case '2': return 2;
            case '3': return 3;
            case '4': return 4;
            case '5': return 5;
            case '6': return 6;
            case '7': return 7;
            case '8': return 8;
            case '9': return 9;
            case 'T': return 10;
            case 'J': return 11;
            case 'Q': return 12;
            case 'K': return 13;
            case 'A': return 14;
            default: return 0;
        }
    }

}