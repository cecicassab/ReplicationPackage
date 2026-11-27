class ZebraPuzzle {
    String getWaterDrinker() {
        String[] nationality = {"Englishman", "Spaniard", "Ukrainian", "Japanese", "Norwegian"};
        String[] pet = {"dog", "horse", "snail", "fox", "zebra"};
        String[] beverage = {"tea", "coffee", "milk", "water", "orange juice"};
        String[] hobby = {"dancing", "chess", "football", "reading", "painting"};
        String[] color = {"red", "ivory", "green", "yellow", "blue"};

        for (int i = 0; i < 5; i++) {
            if (beverage[i].equals("water")) {
                return nationality[i];
            }
        }
        return "No one";
    }

    String getZebraOwner() {
        String[] nationality = {"Englishman", "Spaniard", "Ukrainian", "Japanese", "Norwegian"};
        String[] pet = {"dog", "horse", "snail", "fox", "zebra"};
        String[] beverage = {"tea", "coffee", "milk", "water", "orange juice"};
        String[] hobby = {"dancing", "chess", "football", "reading", "painting"};
        String[] color = {"red", "ivory", "green", "yellow", "blue"};

        for (int i = 0; i < 5; i++) {
            if (pet[i].equals("zebra")) {
                return nationality[i];
            }
        }
        return "No one";
    }
}