class FoodChain {

    private final String[] animals = {
        "fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"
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
        "I don't know why she swallowed the fly. Perhaps she'll die.",
        "",
        "",
        "",
        "",
        "",
        "",
        "She's dead, of course!"
    };

    String verse(int verse) {
        StringBuilder sb = new StringBuilder();
        sb.append("I know an old lady who swallowed a ").append(animals[verse - 1]).".\n");
        sb.append(actions[verse - 1]);
        for (int i = verse - 1; i > 0; i--) {
            sb.append("She swallowed the ").append(animals[i])." to catch the ").append(animals[i - 1]);
            if (i == 2) {
                sb.append(" that wriggled and jiggled and tickled inside her");
            }
            sb.append(".\n");
        }
        sb.append(endings[verse - 1]);
        return sb.toString();
    }

    String verses(int startVerse, int endVerse) {
        StringBuilder sb = new StringBuilder();
        for (int i = startVerse; i <= endVerse; i++) {
            sb.append(verse(i)).append("\n");
        }
        return sb.toString().trim();
    }
}