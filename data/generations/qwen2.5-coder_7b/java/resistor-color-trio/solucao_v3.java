class ResistorColorTrio {
    String label(String[] colors) {
        int[] colorValues = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9};
        int multiplier = colorValues[colorValues.length - 1 - Integer.parseInt(colors[2])];
        int value = Integer.parseInt(colors[0] + colors[1]) * multiplier;
        if (value >= 1000) {
            value /= 1000;
            return value + " kiloohms";
        } else {
            return value + " ohms";
        }
    }
}