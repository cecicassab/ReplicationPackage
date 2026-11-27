class ZebraPuzzle {
    String getWaterDrinker() {
        String[] nationality = {"Englishman", "Spaniard", "Ukrainian", "Japanese", "Norwegian"};
        String[] pet = {"dog", "horse", "snail", "fox", "zebra"};
        String[] beverage = {"coffee", "tea", "milk", "orange juice", "water"};
        String[] hobby = {"dancing", "chess", "football", "reading", "painting"};
        String[] color = {" ivory", " green", " blue", " red", " yellow"};

        for (int i = 0; i < 5; i++) {
            if (beverage[i].equals("water")) {
                return nationality[i];
            }
        }
        return "";
    }

    String getZebraOwner() {
        String[] nationality = {"Englishman", "Spaniard", "Ukrainian", "Japanese", "Norwegian"};
        String[] pet = {"dog", "horse", "snail", "fox", "zebra"};
        String[] beverage = {"coffee", "tea", "milk", "orange juice", "water"};
        String[] hobby = {"dancing", "chess", "football", "reading", "painting"};
        String[] color = {" ivory", " green", " blue", " red", " yellow"};

        for (int i = 0; i < 5; i++) {
            if (pet[i].equals("zebra")) {
                return nationality[i];
            }
        }
        return "";
    }
}