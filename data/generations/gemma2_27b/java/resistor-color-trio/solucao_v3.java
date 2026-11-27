class ResistorColorTrio {
    String label(String[] colors) {
        Map<String, Integer> colorValues = new HashMap<>();
        colorValues.put("black", 0);
        colorValues.put("brown", 1);
        colorValues.put("red", 2);
        colorValues.put("orange", 3);
        colorValues.put("yellow", 4);
        colorValues.put("green", 5);
        colorValues.put("blue", 6);
        colorValues.put("violet", 7);
        colorValues.put("grey", 8);
        colorValues.put("white", 9);

        int mainValue = colorValues.get(colors[0]) * 10 + colorValues.get(colors[1]);
        int zeros = colorValues.get(colors[2]);
        int resistance = mainValue * (int) Math.pow(10, zeros);

        String unit = "ohms";
        if (resistance >= 1000) {
            resistance /= 1000;
            unit = "kiloohms";
        }

        return resistance + " " + unit;
    }
}