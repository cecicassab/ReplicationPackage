class ResistorColorTrio {
    String label(String[] colors) {
        int[] colorValues = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9};
        int multiplier = colorValues[colorValues.length - 1 - colors[2].charAt(0) - '0'];
        int value = colorValues[colors[0].charAt(0) - '0'] * 10 + colorValues[colors[1].charAt(0) - '0'];
        if (multiplier == 0) {
            return value + " ohms";
        } else {
            return value * (int) Math.pow(10, multiplier) + " kiloohms";
        }
    }
}