import java.util.List;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.Map;

class Poker {

    private List<String> hand;

    Poker(List<String> hand) {
        this.hand = hand;
    }

    List<String> getBestHands() {
        List<String> bestHands = new ArrayList<>();
        bestHands.add(getHandRank(hand));
        return bestHands;
    }

    private String getHandRank(List<String> hand) {
        Map<String, Integer> rankCounts = new HashMap<>();
        Map<String, Integer> suitCounts = new HashMap<>();

        for (String card : hand) {
            String rank = card.substring(0, card.length() - 1);
            String suit = card.substring(card.length() - 1);
            rankCounts.put(rank, rankCounts.getOrDefault(rank, 0) + 1);
            suitCounts.put(suit, suitCounts.getOrDefault(suit, 0) + 1);
        }

        if (isRoyalFlush(hand)) {
            return "Royal Flush";
        } else if (isStraightFlush(hand)) {
            return "Straight Flush";
        } else if (isFourOfAKind(rankCounts)) {
            return "Four of a Kind";
        } else if (isFullHouse(rankCounts)) {
            return "Full House";
        } else if (isFlush(suitCounts)) {
            return "Flush";
        } else if (isStraight(hand)) {
            return "Straight";
        } else if (isThreeOfAKind(rankCounts)) {
            return "Three of a Kind";
        } else if (isTwoPair(rankCounts)) {
            return "Two Pair";
        } else if (isOnePair(rankCounts)) {
            return "One Pair";
        } else {
            return "High Card";
        }
    }

    private boolean isRoyalFlush(List<String> hand) {
        return isStraightFlush(hand) && hand.contains("A") && hand.contains("K") && hand.contains("Q") && hand.contains("J") && hand.contains("10");
    }

    private boolean isStraightFlush(List<String> hand) {
        return isFlush(getSuitCounts(hand)) && isStraight(hand);
    }

    private boolean isFourOfAKind(Map<String, Integer> rankCounts) {
        return rankCounts.containsValue(4);
    }

    private boolean isFullHouse(Map<String, Integer> rankCounts) {
        return rankCounts.containsValue(3) && rankCounts.containsValue(2);
    }

    private boolean isFlush(Map<String, Integer> suitCounts) {
        return suitCounts.containsValue(5);
    }

    private boolean isStraight(List<String> hand) {
        List<String> ranks = new ArrayList<>(getRankCounts(hand).keySet());
        Collections.sort(ranks);

        for (int i = 1; i < ranks.size(); i++) {
            if (!ranks.get(i).equals(String.valueOf(Integer.parseInt(ranks.get(i - 1)) + 1))) {
                return false;
            }
        }
        return true;
    }

    private boolean isThreeOfAKind(Map<String, Integer> rankCounts) {
        return rankCounts.containsValue(3);
    }

    private boolean isTwoPair(Map<String, Integer> rankCounts) {
        int pairCount = 0;
        for (int count : rankCounts.values()) {
            if (count == 2) {
                pairCount++;
            }
        }
        return pairCount == 2;
    }

    private boolean isOnePair(Map<String, Integer> rankCounts) {
        return rankCounts.containsValue(2);
    }

    private Map<String, Integer> getRankCounts(List<String> hand) {
        Map<String, Integer> rankCounts = new HashMap<>();
        for (String card : hand) {
            String rank = card.substring(0, card.length() - 1);
            rankCounts.put(rank, rankCounts.getOrDefault(rank, 0) + 1);
        }
        return rankCounts;
    }

    private Map<String, Integer> getSuitCounts(List<String> hand) {
        Map<String, Integer> suitCounts = new HashMap<>();
        for (String card : hand) {
            String suit = card.substring(card.length() - 1);
            suitCounts.put(suit, suitCounts.getOrDefault(suit, 0) + 1);
        }
        return suitCounts;
    }
}