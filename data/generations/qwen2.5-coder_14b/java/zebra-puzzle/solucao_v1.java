import java.util.ArrayList;
import java.util.List;

class ZebraPuzzle {
    private static final int HOUSES = 5;
    private static final String[] NATIONALITIES = {"Englishman", "Spaniard", "Ukrainian", "Norwegian", "Japanese"};
    private static final String[] COLORS = {"red", "green", "ivory", "yellow", "blue"};
    private static final String[] PETS = {"dog", "snail", "fox", "horse", "zebra"};
    private static final String[] DRINKS = {"coffee", "tea", "milk", "orange juice", "water"};
    private static final String[] HOBBIES = {"dancing", "painting", "reading", "football", "chess"};

    private List<int[]> permutations;

    public ZebraPuzzle() {
        permutations = new ArrayList<>();
        generatePermutations(0, new int[HOUSES]);
    }

    private void generatePermutations(int index, int[] current) {
        if (index == HOUSES) {
            if (isValid(current)) {
                permutations.add(current.clone());
            }
            return;
        }
        for (int i = 0; i < HOUSES; i++) {
            if (isValidPlacement(current, i)) {
                current[index] = i;
                generatePermutations(index + 1, current);
            }
        }
    }

    private boolean isValidPlacement(int[] current, int value) {
        for (int i = 0; i < index; i++) {
            if (current[i] == value) {
                return false;
            }
        }
        return true;
    }

    private boolean isValid(int[] current) {
        // Rule 6: The green house is immediately to the right of the ivory house.
        if (current[0] != 1 || current[1] != 2) {
            return false;
        }
        // Rule 15: The Norwegian lives next to the blue house.
        if (Math.abs(current[0] - current[4]) != 1) {
            return false;
        }
        // Rule 11: The person who enjoys reading lives in the house next to the person with the fox.
        if (Math.abs(current[3] - current[2]) != 1) {
            return false;
        }
        // Rule 12: The painter's house is next to the house with the horse.
        if (Math.abs(current[1] - current[3]) != 1) {
            return false;
        }
        return true;
    }

    public String getWaterDrinker() {
        for (int[] permutation : permutations) {
            if (DRINKS[permutation[4]].equals("water")) {
                return NATIONALITIES[permutation[4]];
            }
        }
        return null;
    }

    public String getZebraOwner() {
        for (int[] permutation : permutations) {
            if (PETS[permutation[4]].equals("zebra")) {
                return NATIONALITIES[permutation[4]];
            }
        }
        return null;
    }
}