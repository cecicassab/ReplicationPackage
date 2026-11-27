import java.util.*;

class ZebraPuzzle {
    String getWaterDrinker() {
        return solvePuzzle()[0];
    }

    String getZebraOwner() {
        return solvePuzzle()[1];
    }

    private String[] solvePuzzle() {
        String[] colors = {"red", "green", "ivory", "yellow", "blue"};
        String[] nationalities = {"Englishman", "Spaniard", "Ukrainian", "Norwegian", "Japanese"};
        String[] pets = {"dog", "snail", "fox", "horse", "zebra"};
        String[] drinks = {"coffee", "tea", "milk", "orange juice", "water"};
        String[] hobbies = {"dancing", "painting", "reading", "football", "chess"};

        List<String> colorList = Arrays.asList(colors);
        List<String> nationalityList = Arrays.asList(nationalities);
        List<String> petList = Arrays.asList(pets);
        List<String> drinkList = Arrays.asList(drinks);
        List<String> hobbyList = Arrays.asList(hobbies);

        for (String color : colorList) {
            for (String nationality : nationalityList) {
                for (String pet : petList) {
                    for (String drink : drinkList) {
                        for (String hobby : hobbyList) {
                            if (isValidSolution(color, nationality, pet, drink, hobby)) {
                                return new String[]{nationality, pet};
                            }
                        }
                    }
                }
            }
        }

        throw new RuntimeException("No valid solution found");
    }

    private boolean isValidSolution(String color, String nationality, String pet, String drink, String hobby) {
        if (!color.equals("red") && nationality.equals("Englishman")) return false;
        if (!pet.equals("dog") && nationality.equals("Spaniard")) return false;
        if (!drink.equals("coffee") && color.equals("green")) return false;
        if (!drink.equals("tea") && nationality.equals("Ukrainian")) return false;
        if (!color.equals("green") && !color.equals("ivory") && Math.abs(colorList.indexOf(color) - colorList.indexOf("ivory")) != 1) return false;
        if (!hobby.equals("dancing") && pet.equals("snail")) return false;
        if (!color.equals("yellow") && hobby.equals("painting")) return false;
        if (!drink.equals("milk") && color.equals("middle")) return false;
        if (!color.equals("first") && nationality.equals("Norwegian")) return false;
        if (!hobby.equals("reading") && !pet.equals("fox") && Math.abs(hobbyList.indexOf(hobby) - petList.indexOf("fox")) != 1) return false;
        if (!color.equals("middle") && hobby.equals("painting") && !pet.equals("horse")) return false;
        if (!drink.equals("orange juice") && hobby.equals("football")) return false;
        if (!nationality.equals("Japanese") && hobby.equals("chess")) return false;
        if (!color.equals("first") && !color.equals("blue") && Math.abs(colorList.indexOf(color) - colorList.indexOf("blue")) != 1) return false;

        return true;
    }
}