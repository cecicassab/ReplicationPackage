import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Random;

class DnDCharacter {

    int ability(List<Integer> scores) {
        scores.remove(Collections.min(scores));
        int sum = 0;
        for (int score : scores) {
            sum += score;
        }
        return sum;
    }

    List<Integer> rollDice() {
        List<Integer> rolls = new ArrayList<>();
        Random rand = new Random();
        for (int i = 0; i < 4; i++) {
            rolls.add(rand.nextInt(6) + 1);
        }
        return rolls;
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