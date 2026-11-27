class FoodChain {

    String verse(int verse) {
        String[] animals = {"fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"};
        String[] actions = {"I don't know why she swallowed the fly. Perhaps she'll die.",
                            "It wriggled and jiggled and tickled inside her.",
                            "How absurd to swallow a bird!",
                            "Imagine that, to swallow a cat!",
                            "What a hog, to swallow a dog!",
                            "Just opened her throat and swallowed a goat!",
                            "I don't know how she swallowed a cow!",
                            "She's dead, of course!"};
        StringBuilder verseBuilder = new StringBuilder();
        verseBuilder.append("I know an old lady who swallowed a ").append(animals[verse - 1]).append(".\n");
        verseBuilder.append(actions[verse - 1]).append("\n");
        for (int i = verse - 1; i > 0; i--) {
            verseBuilder.append("She swallowed the ").append(animals[verse - 1]).append(" to catch the ").append(animals[i - 1]).append(".\n");
            verseBuilder.append(actions[i - 1]).append("\n");
        }
        return verseBuilder.toString();
    }

    String verses(int startVerse, int endVerse) {
        StringBuilder versesBuilder = new StringBuilder();
        for (int i = startVerse; i <= endVerse; i++) {
            versesBuilder.append(verse(i)).append("\n\n");
        }
        return versesBuilder.toString();
    }

}