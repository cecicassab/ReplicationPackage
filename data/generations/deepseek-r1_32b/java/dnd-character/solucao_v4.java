import java.util.ArrayList;
import java.util.List;
import java.util.Random;

class DnDCharacter {

    private static Random random = new Random();

    int ability(List<Integer> scores) {
        int sum = 0;
        int min = Integer.MAX_VALUE;
        for (int score : scores) {
            sum += score;
            if (score < min) {
                min = score;
            }
        }
        sum -= min;
        return sum;
    }

    List<Integer> rollDice() {
        List<Integer> rolls = new ArrayList<>();
        for (int i = 0; i < 4; i++) {
            rolls.add(random.nextInt(6) + 1);
        }
        return rolls;
    }

    int modifier(int input) {
        int diff = input - 10;
        int mod = diff / 2;
        if (diff < 0 && diff % 2 != 0) {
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
        int con = getConstitution();
        return 10 + modifier(con);
    }
}