import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Random;

class DnDCharacter {

    int ability(List<Integer> scores) {
        Collections.sort(scores);
        return scores.get(1) + scores.get(2) + scores.get(3);
    }

    List<Integer> rollDice() {
        List<Integer> scores = new ArrayList<>();
        Random random = new Random();
        for (int i = 0; i < 6; i++) {
            List<Integer> diceRolls = new ArrayList<>();
            for (int j = 0; j < 4; j++) {
                diceRolls.add(random.nextInt(6) + 1);
            }
            Collections.sort(diceRolls);
            scores.add(diceRolls.get(1) + diceRolls.get(2) + diceRolls.get(3));
        }
        return scores;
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