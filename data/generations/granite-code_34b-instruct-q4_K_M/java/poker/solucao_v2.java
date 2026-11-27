import java.util.ArrayList;
import java.util.Collections;
import java.util.HashMap;
import java.util.List;
import java.util.Map;

class Poker {

    private List<String> bestHands;

    Poker(List<String> hand) {
        bestHands = new ArrayList<>();
        Map<String, Integer> handMap = new HashMap<>();
        for (String card : hand) {
            if (handMap.containsKey(card)) {
                handMap.put(card, handMap.get(card) + 1);
            } else {
                handMap.put(card, 1);
            }
        }
        int maxCount = Collections.max(handMap.values());
        for (Map.Entry<String, Integer> entry : handMap.entrySet()) {
            if (entry.getValue() == maxCount) {
                bestHands.add(entry.getKey());
            }
        }
    }

    List<String> getBestHands() {
        return bestHands;
    }

}