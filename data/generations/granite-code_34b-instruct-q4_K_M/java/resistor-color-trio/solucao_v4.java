class ResistorColorTrio {
    String label(String[] colors) {
        String[] colorCode = {"black", "brown", "red", "orange", "yellow", "green", "blue", "violet", "grey", "white"};
        int first = 0;
        int second = 0;
        int third = 0;
        for (int i = 0; i < 10; i++) {
            if (colors[0].equals(colorCode[i])) {
                first = i;
            }
            if (colors[1].equals(colorCode[i])) {
                second = i;
            }
            if (colors[2].equals(colorCode[i])) {
                third = i;
            }
        }
        int value = first * 10 + second;
        String result = value + " ohms";
        if (third != 0) {
            if (third == 1) {
                result = value + " kiloohms";
            } else if (third == 2) {
                result = value + " megaohms";
            }
        }
        return result;
    }
}