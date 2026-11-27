class Proverb {

    Proverb(String[] words) {
        this.words = words;
    }

    String recite() {
        String result = "";
        for (int i = 0; i < words.length; i++) {
            String beginning = "For want of a " + words[i];
            String middle = "";
            String end = "";
            if (i == words.length - 1) {
                middle = " the ";
            } else {
                middle = " the " + words[i + 1] + " was lost.";
            }
            result += beginning + middle + end + "\n";
        }
        result += "And all for the want of a " + words[0] + ".";
        return result;
    }

    private String[] words;
}