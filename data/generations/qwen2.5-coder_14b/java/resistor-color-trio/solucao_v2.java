class ResistorColorTrio {
    String label(String[] colors) {
        int firstDigit = getColorValue(colors[0]);
        int secondDigit = getColorValue(colors[1]);
        int multiplier = getColorValue(colors[2]);

        int resistanceValue = (firstDigit * 10 + secondDigit) * (int) Math.pow(10, multiplier);

        if (resistanceValue >= 1000) {
            return (resistanceValue / 1000) + " kiloohms";
        } else {
            return resistanceValue + " ohms";
        }
    }

    private int getColorValue(String color) {
        switch (color) {
            case "black":
                return 0;
            case "brown":
                return 1;
            case "red":
                return 2;
            case "orange":
                return 3;
            case "yellow":
                return 4;
            case "green":
                return 5;
            case "blue":
                return 6;
            case "violet":
                return 7;
            case "grey":
                return 8;
            case "white":
                return 9;
            default:
                throw new IllegalArgumentException("Invalid color: " + color);
        }
    }
}