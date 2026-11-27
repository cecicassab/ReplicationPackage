import java.util.ArrayList;
import java.util.List;

class Proverb {

    private String[] words;

    Proverb(String[] words) {
        this.words = words != null ? words : new String[0];
    }

    String recite() {
        if (words.length == 0) {
            return "";
        }

        List<String> lines = new ArrayList<>();
        for (int i = 0; i < words.length - 1; i++) {
            String line = "For want of a " + words[i] + " the " + words[i + 1] + " was lost.";
            lines.add(line);
        }

        String lastLine = "And all for the want of a " + words[0] + ".";
        lines.add(lastLine);

        return String.join("\n", lines);
    }
}