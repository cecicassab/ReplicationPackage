import java.util.ArrayList;
import java.util.Collections;
import java.util.List;

class Poker {

    private List<String> hand;
    private List<String> bestHands;

    Poker(List<String> hand) {
        this.hand = hand;
        this.bestHands = new ArrayList<>();
    }

    List<String> getBestHands() {
        if (hand.size() < 5) {
            return Collections.emptyList();
        }

        List<String> bestHands = new ArrayList<>();
        int maxCombinations = 0;

        for (int i = 0; i < hand.size() - 4; i++) {
            for (int j = i + 1; j < hand.size() - 3; j++) {
                for (int k = j + 1; k < hand.size() - 2; k++) {
                    for (int l = k + 1; l < hand.size() - 1; l++) {
                        for (int m = l + 1; m < hand.size(); m++) {
                            List<String> currentHands = new ArrayList<>();
                            currentHands.add(hand.get(i));
                            currentHands.add(hand.get(j));
                            currentHands.add(hand.get(k));
                            currentHands.add(hand.get(l));
                            currentHands.add(hand.get(m));

                            int currentCombinations = getCombinations(currentHands);

                            if (currentCombinations > maxCombinations) {
                                maxCombinations = currentCombinations;
                                bestHands.clear();
                                bestHands.add(currentHands.get(0) + currentHands.get(1) + currentHands.get(2) + currentHands.get(3) + currentHands.get(4));
                            } else if (currentCombinations == maxCombinations) {
                                bestHands.add(currentHands.get(0) + currentHands.get(1) + currentHands.get(2) + currentHands.get(3) + currentHands.get(4));
                            }
                        }
                    }
                }
            }
        }

        return bestHands;
    }

    private int getCombinations(List<String> hands) {
        int combinations = 0;

        for (int i = 0; i < hands.size() - 1; i++) {
            for (int j = i + 1; j < hands.size(); j++) {
                if (hands.get(i).charAt(0) == hands.get(j).charAt(0)) {
                    combinations++;
                }
            }
        }

        return combinations;
    }

}