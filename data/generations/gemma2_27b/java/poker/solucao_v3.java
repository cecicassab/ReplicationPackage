import java.util.List;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.Map;

class Poker {

    private List<String> hand;
    private Map<String, Integer> cardValues;

    Poker(List<String> hand) {
        this.hand = hand;
        this.cardValues = new HashMap<>();
        cardValues.put("2", 2);
        cardValues.put("3", 3);
        cardValues.put("4", 4);
        cardValues.put("5", 5);
        cardValues.put("6", 6);
        cardValues.put("7", 7);
        cardValues.put("8", 8);
        cardValues.put("9", 9);
        cardValues.put("T", 10);
        cardValues.put("J", 11);
        cardValues.put("Q", 12);
        cardValues.put("K", 13);
        cardValues.put("A", 14);
    }

    List<String> getBestHands() {
        List<String> bestHands = new ArrayList<>();
        bestHands.add(getHandString(hand));
        return bestHands;
    }

    private String getHandString(List<String> hand) {
        Collections.sort(hand);
        return String.join(",", hand);
    }
}