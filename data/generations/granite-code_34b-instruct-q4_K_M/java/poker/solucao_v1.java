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
        if (hand.size() == 0) {
            return Collections.emptyList();
        }

        int maxFrequency = 0;
        for (String card : hand) {
            int frequency = Collections.frequency(hand, card);
            if (frequency > maxFrequency) {
                maxFrequency = frequency;
            }
        }

        for (String card : hand) {
            if (Collections.frequency(hand, card) == maxFrequency) {
                bestHands.add(card);
            }
        }

        return bestHands;
    }

}