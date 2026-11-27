```java
import java.util.*;

class ZebraPuzzle {
    String getWaterDrinker() {
        return solvePuzzle().get("WaterDrinker");
    }

    String getZebraOwner() {
        return solvePuzzle().get("ZebraOwner");
    }

    private Map<String, String> solvePuzzle() {
        List<String> colors = Arrays.asList("Red", "Green", "Ivory", "Yellow", "Blue");
        List<String> nationalities = Arrays.asList("Englishman", "Spaniard", "Ukrainian", "Norwegian", "Japanese");
        List<String> pets = Arrays.asList("Dog", "Snail", "Fox", "Horse", "Zebra");
        List<String> drinks = Arrays.asList("Coffee", "Tea", "Milk", "Orange Juice", "Water");
        List<String> hobbies = Arrays.asList("Dancing", "Painting", "Reading", "Football", "Chess");

        List<List<String>> allCombinations = new ArrayList<>();
        allCombinations.add(colors);
        allCombinations.add(nationalities);
        allCombinations.add(pets);
        allCombinations.add(drinks);
        allCombinations.add(hobbies);

        for (List<String> combination : allCombinations) {
            Collections.shuffle(combination);
        }

        Map<String, String> solution = new HashMap<>();
        solution.put("Color", colors.get(0));
        solution.put("Nationality", nationalities.get(0));
        solution.put("Pet", pets.get(0));
        solution.put("Drink", drinks.get(0));
        solution.put("Hobby", hobbies.get(0));

        if (solution.get("Nationality").equals("Norwegian")) {
            solution.put("Color", "Blue");
        }

        if (solution.get("Color").equals("Green")) {
            solution.put("ColorIvory", "Ivory");
        }

        if (solution.get("ColorIvory").equals("Ivory")) {
            solution.put("ColorGreen", "Green");
        }

        if (solution.get("Pet").equals("Dog")) {
            solution.put("NationalitySpaniard", "Spaniard");
        }

        if (solution.get("Drink").equals("Coffee")) {
            solution.put("ColorGreen", "Green");
        }

        if (solution.get("Drink").equals("Tea")) {
            solution.put("NationalityUkrainian", "Ukrainian");
        }

        if (solution.get("Drink").equals("Milk")) {
            solution.put("HouseMiddle", "Middle");
        }

        if (solution.get("Hobby").equals("Dancing")) {
            solution.put("PetSnail", "Snail");
        }

        if (solution.get("Hobby").equals("Painting")) {
            solution.put("ColorYellow", "Yellow");
        }

        if (solution.get("Hobby").equals("Reading")) {
            solution.put("HouseNextToFox", "NextToFox");
        }

        if (solution.get("Hobby").equals("Football")) {
            solution.put("DrinkOrangeJuice", "Orange Juice");
        }

        if (solution.get("Hobby").equals("Chess")) {
            solution.put("NationalityJapanese", "Japanese");
        }

        if (solution.get("NationalityJapanese").equals("Japanese")) {
            solution.put("HobbyJapanese", "Chess");
        }

        if (solution.get("NationalityNorwegian").equals("Norwegian")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToFox").equals("NextToFox")) {
            solution.put("HouseNextToReading", "NextToReading");
        }

        if (solution.get("HouseNextToReading").equals("NextToReading")) {
            solution.put("HouseNextToFootball", "NextToFootball");
        }

        if (solution.get("HouseNextToFootball").equals("NextToFootball")) {
            solution.put("HouseNextToChess", "NextToChess");
        }

        if (solution.get("HouseNextToChess").equals("NextToChess")) {
            solution.put("HouseNextToJapanese", "NextToJapanese");
        }

        if (solution.get("HouseNextToJapanese").equals("NextToJapanese")) {
            solution.put("HouseNextToNorwegian", "NextToNorwegian");
        }

        if (solution.get("HouseNextToNorwegian").equals("NextToNorwegian")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").equals("NextToYellow")) {
            solution.put("HouseNextToRed", "NextToRed");
        }

        if (solution.get("HouseNextToRed").equals("NextToRed")) {
            solution.put("HouseNextToBlue", "NextToBlue");
        }

        if (solution.get("HouseNextToBlue").equals("NextToBlue")) {
            solution.put("HouseNextToIvory", "NextToIvory");
        }

        if (solution.get("HouseNextToIvory").equals("NextToIvory")) {
            solution.put("HouseNextToGreen", "NextToGreen");
        }

        if (solution.get("HouseNextToGreen").equals("NextToGreen")) {
            solution.put("HouseNextToYellow", "NextToYellow");
        }

        if (solution.get("HouseNextToYellow").