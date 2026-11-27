import java.util.Collections;
import java.util.List;
import java.util.Random;
import java.util.stream.Collectors;
import java.util.stream.IntStream;

class DnDCharacter {

    private static final int MAX_DICE = 4;
    private static final int MAX_SIDES = 6;
    private static final int MIN_ABILITY_SCORE = 3;
    private static final int MAX_ABILITY_SCORE = 18;
    private static final int MIN_HIT_POINTS = 6;
    private static final int MAX_HIT_POINTS = 20;
    private static final int MIN_ABILITY_MODIFIER = -5;
    private static final int MAX_ABILITY_MODIFIER = 5;

    private final Random random;

    DnDCharacter() {
        this(new Random());
    }

    DnDCharacter(Random random) {
        this.random = random;
    }

    private List<Integer> rollDice() {
        return IntStream.range(0, MAX_DICE)
                .map(i -> random.nextInt(MAX_SIDES) + 1)
                .sorted()
                .boxed()
                .collect(Collectors.toList());
    }

    private int ability(List<Integer> scores) {
        return scores.stream()
                .limit(MAX_DICE - 1)
                .mapToInt(Integer::intValue)
                .sum();
    }

    private int modifier(int input) {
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
        return Math.max(MIN_HIT_POINTS, Math.min(MAX_HIT_POINTS, 10 + modifier(getConstitution())));
    }
}