class ResistorColorTrio {
    String label(String[] colors) {
        String[] colorValues = {"black", "brown", "red", "orange", "yellow", "green", "blue", "violet", "grey", "white"};
        int mainValue = Integer.parseInt(String.valueOf(Arrays.asList(colorValues).indexOf(colors[0])) + String.valueOf(Arrays.asList(colorValues).indexOf(colors[1])));
        int zeros = Arrays.asList(colorValues).indexOf(colors[2]);
        int resistance = mainValue * (int) Math.pow(10, zeros);
        String unit = "ohms";
        if (resistance >= 1000) {
            resistance /= 1000;
            unit = "kiloohms";
        }
        return resistance + " " + unit;
    }
}