import java.util.List;
import java.util.stream.Collectors;

class DnDCharacter {

    int ability(List<Integer> scores) {
        return scores.stream().sorted().limit(3).reduce(0, Integer::sum);
    }

    List<Integer> rollDice() {
        return List.of(1, 2, 3, 4, 5, 6);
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