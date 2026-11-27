import java.util.Collections;
import java.util.List;
import java.util.Random;
import java.util.stream.Collectors;

class DnDCharacter {

    private static final int MAX_DICE_SIDES = 6;
    private static final int MIN_ AbILITIES = 6;
    private static final int MIN_ABILITY_VALUE = 3;
    private static final int MAX_ABILITY_VALUE = 18;
    private static final int MIN_HIT_POINTS = 6;

    private final Random random = new Random();

    int ability(List<Integer> scores) {
        return Collections.max(scores);
    }

    List<Integer> rollDice() {
        return rollDice(4);
    }

    List<Integer> rollDice(int amount) {
        return rollDice(amount, MAX_DICE_SIDES);
    }

    List<Integer> rollDice(int amount, int sides) {
        return IntStream.range(0, amount)
                .map(i -> random.nextInt(sides) + 1)
                .boxed()
                .collect(Collectors.toList());
    }

    int modifier(int input) {
        return Math.floorDiv(input - 10, 2);
    }

    int getStrength() {
        return ability(rollDice(3));
    }

    int getDexterity() {
        return ability(rollDice(3));
    }

    int getConstitution() {
        return ability(rollDice(3));
    }

    int getIntelligence() {
        return ability(rollDice(3));
    }

    int getWisdom() {
        return ability(rollDice(3));
    }

    int getCharisma() {
        return ability(rollDice(3));
    }

    int getHitpoints() {
        return 10 + modifier(getConstitution());
    }
}