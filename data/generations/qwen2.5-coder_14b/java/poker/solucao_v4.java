import java.util.*;

class Poker {

    private List<String> hand;
    private static final Map<String, Integer> rankValue = new HashMap<>();

    static {
        String[] ranks = {"2", "3", "4", "5", "6", "7", "8", "9", "T", "J", "Q", "K", "A"};
        for (int i = 0; i < ranks.length; i++) {
            rankValue.put(ranks[i], i);
        }
    }

    Poker(List<String> hand) {
        this.hand = hand;
    }

    List<String> getBestHands() {
        List<String> bestHands = new ArrayList<>();
        int maxScore = -1;

        for (List<String> hand : getAllPossibleHands()) {
            int score = evaluateHand(hand);
            if (score > maxScore) {
                maxScore = score;
                bestHands.clear();
                bestHands.add(String.join(" ", hand));
            } else if (score == maxScore) {
                bestHands.add(String.join(" ", hand));
            }
        }

        return bestHands;
    }

    private List<List<String>> getAllPossibleHands() {
        List<List<String>> allHands = new ArrayList<>();
        Collections.sort(hand, (a, b) -> rankValue.get(b.substring(0, 1)) - rankValue.get(a.substring(0, 1)));
        permute(hand, 0, allHands);
        return allHands;
    }

    private void permute(List<String> arr, int k, List<List<String>> allHands) {
        if (k == arr.size()) {
            allHands.add(new ArrayList<>(arr));
        } else {
            for (int i = k; i < arr.size(); i++) {
                Collections.swap(arr, i, k);
                permute(arr, k + 1, allHands);
                Collections.swap(arr, k, i);
            }
        }
    }

    private int evaluateHand(List<String> hand) {
        List<Integer> ranks = new ArrayList<>();
        List<Character> suits = new ArrayList<>();

        for (String card : hand) {
            ranks.add(rankValue.get(card.substring(0, 1)));
            suits.add(card.charAt(1));
        }

        Collections.sort(ranks, Collections.reverseOrder());

        boolean isStraight = isStraight(ranks);
        boolean isFlush = isFlush(suits);
        boolean isRoyalFlush = isRoyalFlush(ranks, suits);
        boolean isStraightFlush = isStraightFlush(isStraight, isFlush);
        boolean isFourOfAKind = isFourOfAKind(ranks);
        boolean isFullHouse = isFullHouse(ranks);
        boolean isThreeOfAKind = isThreeOfAKind(ranks);
        boolean isTwoPair = isTwoPair(ranks);
        boolean isOnePair = isOnePair(ranks);

        if (isRoyalFlush) {
            return 9;
        } else if (isStraightFlush) {
            return 8;
        } else if (isFourOfAKind) {
            return 7;
        } else if (isFullHouse) {
            return 6;
        } else if (isFlush) {
            return 5;
        } else if (isStraight) {
            return 4;
        } else if (isThreeOfAKind) {
            return 3;
        } else if (isTwoPair) {
            return 2;
        } else if (isOnePair) {
            return 1;
        } else {
            return 0;
        }
    }

    private boolean isRoyalFlush(List<Integer> ranks, List<Character> suits) {
        return isStraight(ranks) && isFlush(suits) && ranks.get(0) == 12;
    }

    private boolean isStraightFlush(boolean isStraight, boolean isFlush) {
        return isStraight && isFlush;
    }

    private boolean isFourOfAKind(List<Integer> ranks) {
        return ranks.get(0) == ranks.get(1) && ranks.get(1) == ranks.get(2) && ranks.get(2) == ranks.get(3);
    }

    private boolean isFullHouse(List<Integer> ranks) {
        return (ranks.get(0) == ranks.get(1) && ranks.get(1) == ranks.get(2) && ranks.get(3) == ranks.get(4)) ||
               (ranks.get(0) == ranks.get(1) && ranks.get(2) == ranks.get(3) && ranks.get(3) == ranks.get(4));
    }

    private boolean isFlush(List<Character> suits) {
        for (int i = 1; i < suits.size(); i++) {
            if (!suits.get(i).equals(suits.get(0))) {
                return false;
            }
        }
        return true;
    }

    private boolean isStraight(List<Integer> ranks) {
        for (int i = 1; i < ranks.size(); i++) {
            if (ranks.get(i) != ranks.get(i - 1) - 1) {
                return false;
            }
        }
        return true;
    }

    private boolean isThreeOfAKind(List<Integer> ranks) {
        for (int i = 0; i < ranks.size() - 2; i++) {
            if (ranks.get(i) == ranks.get(i + 1) && ranks.get(i + 1) == ranks.get(i + 2)) {
                return true;
            }
        }
        return false;
    }

    private boolean isTwoPair(List<Integer> ranks) {
        int count = 0;
        for (int i = 0; i < ranks.size() - 1; i++) {
            if (ranks.get(i) == ranks.get(i + 1)) {
                count++;
                i++;
            }
        }
        return count == 2;
    }

    private boolean isOnePair(List<Integer> ranks) {
        for (int i = 0; i < ranks.size() - 1; i++) {
            if (ranks.get(i) == ranks.get(i + 1)) {
                return true;
            }
        }
        return false;
    }
}