class ResistorColorTrio {
    String label(String[] colors) {
        int[] colorValues = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9};
        int value = colorValues[colorValues.indexOf(colors[0])] * 10 + colorValues[colorValues.indexOf(colors[1])];
        int zeros = colorValues[colorValues.indexOf(colors[2])];
        String unit = zeros == 0 ? " ohms" : zeros == 1 ? " kiloohms" : zeros == 2 ? " megaohms" : zeros == 3 ? " gigaohms" : " teraohms";
        return value * Math.pow(10, zeros) + unit;
    }
}