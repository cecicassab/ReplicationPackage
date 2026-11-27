class FoodChain {

    String verse(int verse) {
        String[] animals = {"fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"};
        String[] actions = {"", "wriggled and jiggled and tickled inside her", "How absurd to swallow a bird!", "Imagine that, to swallow a cat!", "What a hog, to swallow a dog!", "Just opened her throat and swallowed a goat!", "I don't know how she swallowed a cow!", "She's dead, of course!"};
        StringBuilder sb = new StringBuilder();
        sb.append("I know an old lady who swallowed a ").append(animals[verse - 1]).append(".\n");
        if (verse > 1) {
            sb.append(actions[verse - 1]).append("\n");
        }
        for (int i = verse; i > 1; i--) {
            sb.append("She swallowed the ").append(animals[i - 1]).append(" to catch the ").append(animals[i - 2]).append(".\n");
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