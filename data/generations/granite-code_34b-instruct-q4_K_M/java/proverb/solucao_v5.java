class Proverb {

    Proverb(String[] words) {
        this.words = words;
    }

    String recite() {
        StringBuilder sb = new StringBuilder();
        for (int i = 0; i < words.length; i++) {
            sb.append("For want of a ")
                    .append(words[i])
                    .append(" the ");
            if (i == words.length - 1) {
                sb.append("kingdom");
            } else {
                sb.append(words[i + 1]);
            }
            sb.append(" was lost.\n");
        }
        sb.append("And all for the want of a ")
                .append(words[0])
                .append(".");
        return sb.toString();
    }

    private String[] words;

}