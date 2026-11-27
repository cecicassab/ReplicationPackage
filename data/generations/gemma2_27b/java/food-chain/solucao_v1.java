class FoodChain {

    String[] animals = {"fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"};
    String[] actions = {"swallowed a", "caught the"};
    String[] descriptions = {"It wriggled and jiggled and tickled inside her.",
                            "How absurd to swallow a bird!",
                            "Imagine that, to swallow a cat!",
                            "What a hog, to swallow a dog!",
                            "Just opened her throat and swallowed a goat!",
                            "I don't know how she swallowed a cow!",
                            "She's dead, of course!"};

    String verse(int verse) {
        StringBuilder sb = new StringBuilder();
        sb.append("I know an old lady who swallowed a ").append(animals[verse - 1]).append(".\n");
        if (verse == 1) {
            sb.append("I don't know why she swallowed the ").append(animals[verse - 1]).append(". Perhaps she'll die.");
        } else {
            sb.append(descriptions[verse - 2]).append("\n");
            for (int i = verse - 2; i >= 0; i--) {
                sb.append("She ").append(actions[0]).append(" ").append(animals[i]).append(" ").append(actions[1]).append(" ").append(animals[i + 1]).append(".\n");
            }
            sb.append("I don't know why she swallowed the ").append(animals[verse - 1]).append(". Perhaps she'll die.");
        }
        return sb.toString();
    }

    String verses(int startVerse, int endVerse) {
        StringBuilder sb = new StringBuilder();
        for (int i = startVerse; i <= endVerse; i++) {
            sb.append(verse(i)).append("\n\n");
        }
        return sb.toString();
    }

}