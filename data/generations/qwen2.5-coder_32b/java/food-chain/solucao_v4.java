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

    private final String[] additionalLines = {
        "",
        "It wriggled and jiggled and tickled inside her.",
        "How absurd to swallow a bird!",
        "Imagine that, to swallow a cat!",
        "What a hog, to swallow a dog!",
        "Just opened her throat and swallowed a goat!",
        "I don't know how she swallowed a cow!",
        "She's dead, of course!"
    };

    String verse(int verse) {
        if (verse == 8) {
            return "I know an old lady who swallowed a horse.\n" + additionalLines[7];
        }
        StringBuilder sb = new StringBuilder();
        sb.append("I know an old lady who swallowed a ").append(animals[verse - 1]).".\n");
        sb.append(additionalLines[verse - 1]).append("\n");
        for (int i = verse - 1; i > 0; i--) {
            sb.append("She swallowed the ").append(animals[i])." to catch the ").append(animals[i - 1]);
            if (i == 2) {
                sb.append(" that ").append(additionalLines[i - 1].split(" ")[0])." and ").append(additionalLines[i - 1].split(" ")[1]).".\n");
            } else {
                sb.append(".\n");
            }
        }
        sb.append("I don't know why she swallowed the fly. Perhaps she'll die.\n");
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