class ResistorColorTrio {
    String label(String[] colors) {
        int first = colorToNumber(colors[0]);
        int second = colorToNumber(colors[1]);
        int third = colorToNumber(colors[2]);
        int value = first * 10 + second;
        String ohms = value + " ohms";
        if (third > 0) {
            int zeros = third - 1;
            int power = (int) Math.pow(10, zeros);
            value *= power;
            ohms = value + " ohms";
            if (zeros == 4) {
                ohms = value + " kiloohms";
            } else if (zeros == 7) {
                ohms = value + " megohms";
            } else if (zeros == 10) {
                ohms = value + " gigohms";
            }
        }
        return ohms;
    }

    private int colorToNumber(String color) {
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