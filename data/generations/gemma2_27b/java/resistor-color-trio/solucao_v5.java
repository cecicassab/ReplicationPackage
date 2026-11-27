class ResistorColorTrio {
    String label(String[] colors) {
        int[] colorValues = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9};
        int mainValue = (colorValues[Arrays.asList(colors).indexOf("black")] * 10) + colorValues[Arrays.asList(colors).indexOf("brown")];
        int zeros = colorValues[Arrays.asList(colors).indexOf("red")];
        int resistance = mainValue * (int) Math.pow(10, zeros);
        if (resistance >= 1000) {
            return (resistance / 1000) + " kiloohms";
        } else {
            return resistance + " ohms";
        }
    }
}