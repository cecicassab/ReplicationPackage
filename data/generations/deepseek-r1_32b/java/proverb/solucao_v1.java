import java.util.ArrayList;
import java.util.List;

class Proverb {

    private String[] words;

    Proverb(String[] words) {
        if (words == null) {
            this.words = new String[0];
        } else {
            this.words = words;
        }
    }

    String recite() {
        List<String> lines = new ArrayList<>();
        for (int i = 0; i < words.length - 1; i++) {
            lines.add("For want of a " + words[i] + " the " + words[i + 1] + " was lost.");
        }
        if (words.length > 0) {
            lines.add("And all for the want of a " + words[0] + ".");
        }
        return String.join("\n", lines);
    }
}