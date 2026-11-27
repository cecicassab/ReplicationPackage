class Proverb {

    Proverb(String[] words) {
        this.words = words;
    }

    String recite() {
        String result = "";
        for (int i = 0; i < words.length; i++) {
            result += "For want of a " + words[i];
            if (i == words.length - 1) {
                result += " the " + "kingdom" + " was lost.\n";
            } else {
                result += " the " + words[i + 1] + " was lost.\n";
            }
        }
        result += "And all for the want of a " + words[0] + ".";
        return result;
    }

    private String[] words;
}