import java.util.List;
import java.util.stream.Collectors;
import java.util.stream.IntStream;

class DnDCharacter {

    int ability(List<Integer> scores) {
        return scores.stream().max(Integer::compareTo).get();
    }

    List<Integer> rollDice() {
        return IntStream.range(0, 4)
                .map(i -> (int) (Math.random() * 6) + 1)
                .boxed()
                .sorted()
                .collect(Collectors.toList());
    }

    int modifier(int input) {
        return Math.floorDiv(input - 10, 2);
    }

    int getStrength() {
        return ability(rollDice());
    }

    int getDexterity() {
        return ability(rollDice());
    }

    int getConstitution() {
        return ability(rollDice());
    }

    int getIntelligence() {
        return ability(rollDice());
    }

    int getWisdom() {
        return ability(rollDice());
    }

    int getCharisma() {
        return ability(rollDice());
    }

    int getHitpoints() {
        return 10 + modifier(getConstitution());
    }
}