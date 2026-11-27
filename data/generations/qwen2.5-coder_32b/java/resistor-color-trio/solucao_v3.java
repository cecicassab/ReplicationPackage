class ResistorColorTrio {
    String label(String[] colors) {
        int[] colorValues = {0, 1, 2, 3, 4, 5, 6, 7, 8, 9};
        String[] colorNames = {"black", "brown", "red", "orange", "yellow", "green", "blue", "violet", "grey", "white"};
        
        int firstDigit = 0;
        int secondDigit = 0;
        int zeros = 0;
        
        for (int i = 0; i < colorNames.length; i++) {
            if (colors[0].equals(colorNames[i])) {
                firstDigit = colorValues[i];
            }
            if (colors[1].equals(colorNames[i])) {
                secondDigit = colorValues[i];
            }
            if (colors[2].equals(colorNames[i])) {
                zeros = colorValues[i];
            }
        }
        
        int value = (firstDigit * 10 + secondDigit) * (int) Math.pow(10, zeros);
        
        if (value >= 1000) {
            return (value / 1000) + " kiloohms";
        } else {
            return value + " ohms";
        }
    }
}