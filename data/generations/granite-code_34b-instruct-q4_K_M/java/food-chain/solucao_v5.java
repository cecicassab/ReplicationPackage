class FoodChain {

    String verse(int verse) {
        if (verse == 1) {
            return "I know an old lady who swallowed a fly.\n" +
                    "I don't know why she swallowed the fly. Perhaps she'll die.\n";
        }
        if (verse == 2) {
            return "I know an old lady who swallowed a spider.\n" +
                    "It wriggled and jiggled and tickled inside her.\n" +
                    "She swallowed the spider to catch the fly.\n" +
                    "I don't know why she swallowed the fly. Perhaps she'll die.\n";
        }
        if (verse == 3) {
            return "I know an old lady who swallowed a bird.\n" +
                    "How absurd to swallow a bird!\n" +
                    "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\n" +
                    "She swallowed the spider to catch the fly.\n" +
                    "I don't know why she swallowed the fly. Perhaps she'll die.\n";
        }
        if (verse == 4) {
            return "I know an old lady who swallowed a cat.\n" +
                    "Imagine that, to swallow a cat!\n" +
                    "She swallowed the cat to catch the bird.\n" +
                    "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\n" +
                    "She swallowed the spider to catch the fly.\n" +
                    "I don't know why she swallowed the fly. Perhaps she'll die.\n";
        }
        if (verse == 5) {
            return "I know an old lady who swallowed a dog.\n" +
                    "What a hog, to swallow a dog!\n" +
                    "She swallowed the dog to catch the cat.\n" +
                    "She swallowed the cat to catch the bird.\n" +
                    "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\n" +
                    "She swallowed the spider to catch the fly.\n" +
                    "I don't know why she swallowed the fly. Perhaps she'll die.\n";
        }
        if (verse == 6) {
            return "I know an old lady who swallowed a goat.\n" +
                    "Just opened her throat and swallowed a goat!\n" +
                    "She swallowed the goat to catch the dog.\n" +
                    "She swallowed the dog to catch the cat.\n" +
                    "She swallowed the cat to catch the bird.\n" +
                    "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\n" +
                    "She swallowed the spider to catch the fly.\n" +
                    "I don't know why she swallowed the fly. Perhaps she'll die.\n";
        }
        if (verse == 7) {
            return "I know an old lady who swallowed a cow.\n" +
                    "I don't know how she swallowed a cow!\n" +
                    "She swallowed the cow to catch the goat.\n" +
                    "She swallowed the goat to catch the dog.\n" +
                    "She swallowed the dog to catch the cat.\n" +
                    "She swallowed the cat to catch the bird.\n" +
                    "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\n" +
                    "She swallowed the spider to catch the fly.\n" +
                    "I don't know why she swallowed the fly. Perhaps she'll die.\n";
        }
        if (verse == 8) {
            return "I know an old lady who swallowed a horse.\n" +
                    "She's dead, of course!\n";
        }
        return "";
    }

    String verses(int startVerse, int endVerse) {
        String lyrics = "";
        for (int i = startVerse; i <= endVerse; i++) {
            lyrics += verse(i);
            if (i != endVerse) {
                lyrics += "\n";
            }
        }
        return lyrics;
    }

}