class ResistorColorTrio {
    String label(String[] colors) {
        int[] colorValues = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9};
        int mainValue = colorValues[colorValues.indexOf(colors[0])] * 10 + colorValues[colorValues.indexOf(colors[1])];
        int zeros = colorValues[colorValues.indexOf(colors[2])];
        String result = mainValue * (int) Math.pow(10, zeros) + " ohms";
        if (zeros >= 3) {
            result = result.replace(" ohms", " kiloohms");
        }
        return result;
    }
}