class Proverb {

    Proverb(String[] words) {
        this.words = words;
    }

    String recite() {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < words.length - 1; i++) {
            sb.append(String.format("For want of a %s the %s was lost.\n", words[i], words[i + 1]));
        }
        sb.append("And all for the want of a ").append(words[0]).append(".");
        return sb.toString();
    }

    private String[] words;
}