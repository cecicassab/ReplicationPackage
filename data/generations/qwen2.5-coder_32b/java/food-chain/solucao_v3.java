class FoodChain {

    private final String[] animals = {
        "fly",
        "spider",
        "bird",
        "cat",
        "dog",
        "goat",
        "cow",
        "horse"
    };

    private final String[] actions = {
        "",
        "It wriggled and jiggled and tickled inside her.\n",
        "How absurd to swallow a bird!\n",
        "Imagine that, to swallow a cat!\n",
        "What a hog, to swallow a dog!\n",
        "Just opened her throat and swallowed a goat!\n",
        "I don't know how she swallowed a cow!\n",
        ""
    };

    private final String[] endings = {
        "I don't know why she swallowed the fly. Perhaps she'll die.\n",
        "She's dead, of course!\n"
    };

    String verse(int verse) {
        if (verse == 8) {
            return "I know an old lady who swallowed a horse.\n" + endings[1];
        }
        StringBuilder sb = new StringBuilder();
        sb.append("I know an old lady who swallowed a ").append(animals[verse - 1]).append(".\n");
        sb.append(actions[verse - 1]);
        for (int i = verse - 1; i > 0; i--) {
            sb.append("She swallowed the ").append(animals[i]).append(" to catch the ");
            if (i == 2) {
                sb.append(animals[i - 1]).append(" that ").append(actions[i - 1].trim()).append(" ");
            } else {
                sb.append(animals[i - 1]).append(".");
            }
            sb.append("\n");
        }
        sb.append(endings[0]);
        return sb.toString();
    }

    String verses(int startVerse, int endVerse) {
        StringBuilder sb = new StringBuilder();
        for (int i = startVerse; i <= endVerse; i++) {
            sb.append(verse(i));
            if (i < endVerse) {
                sb.append("\n");
            }
        }
        return sb.toString();
    }
}