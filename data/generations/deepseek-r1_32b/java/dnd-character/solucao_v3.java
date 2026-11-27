import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Random;

class DnDCharacter {

    private static Random random = new Random();

    int ability(List<Integer> scores) {
        List<Integer> sorted = new ArrayList<>(scores);
        Collections.sort(sorted);
        int sum = 0;
        for (int i = sorted.size() - 3; i < sorted.size(); i++) {
            sum += sorted.get(i);
        }
        return sum;
    }

    List<Integer> rollDice() {
        List<Integer> dice = new ArrayList<>();
        for (int i = 0; i < 4; i++) {
            dice.add(random.nextInt(6) + 1);
        }
        return dice;
    }

    int modifier(int input) {
        return (int) Math.floor((input - 10) / 2.0);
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
        int con = getConstitution();
        return 10 + modifier(con);
    }
}