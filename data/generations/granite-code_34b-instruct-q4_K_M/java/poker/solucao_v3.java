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

        for (int i = 0; i < hand.size(); i++) {
            for (int j = i + 1; j < hand.size(); j++) {
                for (int k = j + 1; k < hand.size(); k++) {
                    for (int l = k + 1; l < hand.size(); l++) {
                        for (int m = l + 1; m < hand.size(); m++) {
                            int combinations = getCombinations(i, j, k, l, m);

                            if (combinations > maxCombinations) {
                                maxCombinations = combinations;
                                bestHands.clear();
                                bestHands.add(hand.get(i));
                                bestHands.add(hand.get(j));
                                bestHands.add(hand.get(k));
                                bestHands.add(hand.get(l));
                                bestHands.add(hand.get(m));
                            } else if (combinations == maxCombinations) {
                                bestHands.add(hand.get(i));
                                bestHands.add(hand.get(j));
                                bestHands.add(hand.get(k));
                                bestHands.add(hand.get(l));
                                bestHands.add(hand.get(m));
                            }
                        }
                    }
                }
            }
        }

        return bestHands;
    }

    private int getCombinations(int i, int j, int k, int l, int m) {
        int combinations = 0;

        if (hand.get(i).equals(hand.get(j)) && hand.get(j).equals(hand.get(k)) && hand.get(k).equals(hand.get(l)) && hand.get(l).equals(hand.get(m))) {
            combinations += 13;
        } else if (hand.get(i).equals(hand.get(j)) || hand.get(j).equals(hand.get(k)) || hand.get(k).equals(hand.get(l)) || hand.get(l).equals(hand.get(m))) {
            combinations += 6;
        } else {
            combinations += 1;
        }

        return combinations;
    }

}