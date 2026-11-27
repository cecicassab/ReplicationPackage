import java.util.ArrayList;
import java.util.List;

class Proverb {

    private String[] words;

    Proverb(String[] words) {
        this.words = words;
    }

    String recite() {
        if (words == null || words.length == 0) {
            return "";
        }

        List<String> lines = new ArrayList<>();

        for (int i = 0; i < words.length - 1; i++) {
            String current = words[i];
            String next = words[i + 1];
            lines.add("For want of a " + current + " the " + next + " was lost.");
        }

        lines.add("And all for the want of a " + words[0] + ".");

        return String.join("\n", lines);
    }
}