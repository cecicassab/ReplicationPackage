class Proverb {

    Proverb(String[] words) {
        // Constructor implementation is not needed for this problem
    }

    String recite() {
        StringBuilder proverb = new StringBuilder();
        for (int i = 0; i < words.length; i++) {
            if (i < words.length - 1) {
                proverb.append("For want of a ").append(words[i]).append(" the ").append(words[i + 1]).append(" was lost.\n");
            } else {
                proverb.append("And all for the want of a ").append(words[i]).append(".");
            }
        }
        return proverb.toString();
    }

}