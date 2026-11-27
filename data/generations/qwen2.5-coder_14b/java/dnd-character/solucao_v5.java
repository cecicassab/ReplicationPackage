import java.util.ArrayList;
import java.util.Collections;
import java.util.List;
import java.util.Random;

class DnDCharacter {

    private static final int NUMBER_OF_DICE = 4;
    private static final int SIDES_ON_DICE = 6;
    private static final int BASE_HITPOINTS = 10;

    private int strength;
    private int dexterity;
    private int constitution;
    private int intelligence;
    private int wisdom;
    private int charisma;
    private int hitpoints;

    public DnDCharacter() {
        this.strength = ability(rollDice());
        this.dexterity = ability(rollDice());
        this.constitution = ability(rollDice());
        this.intelligence = ability(rollDice());
        this.wisdom = ability(rollDice());
        this.charisma = ability(rollDice());
        this.hitpoints = BASE_HITPOINTS + modifier(this.constitution);
    }

    int ability(List<Integer> scores) {
        scores.remove(Collections.min(scores));
        return scores.stream().mapToInt(Integer::intValue).sum();
    }

    List<Integer> rollDice() {
        List<Integer> diceRolls = new ArrayList<>();
        Random random = new Random();
        for (int i = 0; i < NUMBER_OF_DICE; i++) {
            diceRolls.add(random.nextInt(SIDES_ON_DICE) + 1);
        }
        return diceRolls;
    }

    int modifier(int input) {
        return (input - 10) / 2;
    }

    int getStrength() {
        return strength;
    }

    int getDexterity() {
        return dexterity;
    }

    int getConstitution() {
        return constitution;
    }

    int getIntelligence() {
        return intelligence;
    }

    int getWisdom() {
        return wisdom;
    }

    int getCharisma() {
        return charisma;
    }

    int getHitpoints() {
        return hitpoints;
    }
}