import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Random;

class DnDCharacter {

    int ability(List<Integer> scores) {
        List<Integer> sorted = new ArrayList<>(scores);
        Collections.sort(sorted);
        int sum = 0;
        for (int i = 1; i < sorted.size(); i++) {
            sum += sorted.get(i);
        }
        return sum;
    }

    List<Integer> rollDice() {
        List<Integer> dice = new ArrayList<>();
        Random rand = new Random();
        for (int i = 0; i < 4; i++) {
            dice.add(rand.nextInt(6) + 1);
        }
        return dice;
    }

    int modifier(int input) {
        int mod = (input - 10) / 2;
        if (input < 10 && (input - 10) % 2 != 0) {
            mod--;
        }
        return mod;
    }

    int getStrength() {
        List<Integer> rolls = rollDice();
        return ability(rolls);
    }

    int getDexterity() {
        List<Integer> rolls = rollDice();
        return ability(rolls);
    }

    int getConstitution() {
        List<Integer> rolls = rollDice();
        return ability(rolls);
    }

    int getIntelligence() {
        List<Integer> rolls = rollDice();
        return ability(rolls);
    }

    int getWisdom() {
        List<Integer> rolls = rollDice();
        return ability(rolls);
    }

    int getCharisma() {
        List<Integer> rolls = rollDice();
        return ability(rolls);
    }

    int getHitpoints() {
        return 10 + modifier(getConstitution());
    }
}