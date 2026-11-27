import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.stream.Collectors;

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

        List<String> sortedHand = hand.stream()
                .sorted()
                .collect(Collectors.toList());

        checkForStraightFlush(sortedHand);
        checkForFourOfAKind(sortedHand);
        checkForFullHouse(sortedHand);
        checkFor Flush(sortedHand);
        checkForStraight(sortedHand);
        checkForThreeOfAKind(sortedHand);
        checkForTwoPair(sortedHand);
        checkForPair(sortedHand);
        checkForHighCard(sortedHand);

        return bestHands;
    }

    private void checkForStraightFlush(List<String> sortedHand) {
        // implementation
    }

    private void checkForFourOfAKind(List<String> sortedHand) {
        // implementation
    }

    private void checkForFullHouse(List<String> sortedHand) {
        // implementation
    }

    private void checkForFlush(List<String> sortedHand) {
        // implementation
    }

    private void checkForStraight(List<String> sortedHand) {
        // implementation
    }

    private void checkForThreeOfAKind(List<String> sortedHand) {
        // implementation
    }

    private void checkForTwoPair(List<String> sortedHand) {
        // implementation
    }

    private void checkForPair(List<String> sortedHand) {
        // implementation
    }

    private void checkForHighCard(List<String> sortedHand) {
        // implementation
    }

}