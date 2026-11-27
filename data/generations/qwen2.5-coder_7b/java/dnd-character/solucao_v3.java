import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Random;

class DnDCharacter {

    private Random random = new Random();

    int ability(List<Integer> scores) {
        return scores.stream().mapToInt(Integer::intValue).sum();
    }

    List<Integer> rollDice() {
        List<Integer> dice = new ArrayList<>();
        for (int i = 0; i < 4; i++) {
            dice.add(random.nextInt(6) + 1);
        }
        Collections.sort(dice);
        dice.remove(0);
        return dice;
    }

    int modifier(int input) {
        return (input - 10) / 2;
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