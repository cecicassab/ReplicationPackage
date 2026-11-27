class FoodChain {

    String verse(int verse) {
        String[] ladies = {"fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"};
        String[] actions = {"swallowed", "to catch", "to catch", "to catch", "to catch", "to catch", "to catch", "to catch"};
        String[] objects = {"fly", "spider that wriggled and jiggled and tickled inside her", "bird", "cat", "dog", "goat", "cow", "horse"};
        String[] why = {"Perhaps she'll die", "I don't know why she swallowed the fly. Perhaps she'll die", "I don't know why she swallowed the spider. Perhaps she'll die", "I don't know why she swallowed the bird. Perhaps she'll die", "I don't know why she swallowed the cat. Perhaps she'll die", "I don't know why she swallowed the dog. Perhaps she'll die", "I don't know why she swallowed the goat. Perhaps she'll die", "I don't know why she swallowed the cow. Perhaps she'll die", "She's dead, of course!"};

        if (verse == 8) {
            return String.format("I know an old lady who swallowed a %s.\n%s\n", ladies[verse - 1], why[verse - 1]);
        } else if (verse == 1) {
            return String.format("I know an old lady who swallowed a %s.\n%s\n", ladies[verse - 1], why[verse - 1]);
        } else {
            return String.format("I know an old lady who swallowed a %s.\n%s %s %s.\n%s\n", ladies[verse - 1], ladies[verse - 2], actions[verse - 2], objects[verse - 2], why[verse - 1]);
        }
    }

    String verses(int startVerse, int endVerse) {
        String lyrics = "";
        for (int i = startVerse; i <= endVerse; i++) {
            lyrics += verse(i) + "\n";
        }
        return lyrics;
    }

}