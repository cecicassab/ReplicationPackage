class ResistorColorTrio {
    String label(String[] colors) {
        int first = colorToNumber(colors[0]);
        int second = colorToNumber(colors[1]);
        int third = colorToNumber(colors[2]);
        int value = first * 10 + second;
        String ohms = value + " ohms";
        if (third > 0) {
            ohms += " " + getPrefix(third) + "ohms";
        }
        return ohms;
    }

    private int colorToNumber(String color) {
        switch (color) {
            case "black": return 0;
            case "brown": return 1;
            case "red": return 2;
            case "orange": return 3;
            case "yellow": return 4;
            case "green": return 5;
            case "blue": return 6;
            case "violet": return 7;
            case "grey": return 8;
            case "white": return 9;
            default: throw new IllegalArgumentException("Invalid color: " + color);
        }
    }

    private String getPrefix(int third) {
        switch (third) {
            case 1: return "kilo";
            case 2: return "mega";
            case 3: return "giga";
            default: throw new IllegalArgumentException("Invalid third color: " + third);
        }
    }
}