class ResistorColorTrio {
    String label(String[] colors) {
        int mainValue = Integer.parseInt(String.valueOf(colorCode(colors[0])) + String.valueOf(colorCode(colors[1])));
        int multiplier = 1;
        if (mainValue >= 1000) {
            multiplier = 1000;
            mainValue = mainValue / 1000;
        }
        String ohms = mainValue + " ohms";
        if (multiplier == 1000) {
            ohms = mainValue + " kiloohms";
        }
        return ohms;
    }

    int colorCode(String color) {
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
                return 0;
        }
    }
}