class FoodChain {

    String verse(int verse) {
        StringBuilder sb = new StringBuilder();
        switch (verse) {
            case 1:
                sb.append("I know an old lady who swallowed a fly.\n");
                sb.append("I don't know why she swallowed the fly. Perhaps she'll die.\n");
                break;
            case 2:
                sb.append("I know an old lady who swallowed a spider.\n");
                sb.append("It wriggled and jiggled and tickled inside her.\n");
                sb.append("She swallowed the spider to catch the fly.\n");
                sb.append("I don't know why she swallowed the fly. Perhaps she'll die.\n");
                break;
            case 3:
                sb.append("I know an old lady who swallowed a bird.\n");
                sb.append("How absurd to swallow a bird!\n");
                sb.append("She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\n");
                sb.append("She swallowed the spider to catch the fly.\n");
                sb.append("I don't know why she swallowed the fly. Perhaps she'll die.\n");
                break;
            case 4:
                sb.append("I know an old lady who swallowed a cat.\n");
                sb.append("Imagine that, to swallow a cat!\n");
                sb.append("She swallowed the cat to catch the bird.\n");
                sb.append("She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\n");
                sb.append("She swallowed the spider to catch the fly.\n");
                sb.append("I don't know why she swallowed the fly. Perhaps she'll die.\n");
                break;
            case 5:
                sb.append("I know an old lady who swallowed a dog.\n");
                sb.append("What a hog, to swallow a dog!\n");
                sb.append("She swallowed the dog to catch the cat.\n");
                sb.append("She swallowed the cat to catch the bird.\n");
                sb.append("She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\n");
                sb.append("She swallowed the spider to catch the fly.\n");
                sb.append("I don't know why she swallowed the fly. Perhaps she'll die.\n");
                break;
            case 6:
                sb.append("I know an old lady who swallowed a goat.\n");
                sb.append("Just opened her throat and swallowed a goat!\n");
                sb.append("She swallowed the goat to catch the dog.\n");
                sb.append("She swallowed the dog to catch the cat.\n");
                sb.append("She swallowed the cat to catch the bird.\n");
                sb.append("She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\n");
                sb.append("She swallowed the spider to catch the fly.\n");
                sb.append("I don't know why she swallowed the fly. Perhaps she'll die.\n");
                break;
            case 7:
                sb.append("I know an old lady who swallowed a cow.\n");
                sb.append("I don't know how she swallowed a cow!\n");
                sb.append("She swallowed the cow to catch the goat.\n");
                sb.append("She swallowed the goat to catch the dog.\n");
                sb.append("She swallowed the dog to catch the cat.\n");
                sb.append("She swallowed the cat to catch the bird.\n");
                sb.append("She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.\n");
                sb.append("She swallowed the spider to catch the fly.\n");
                sb.append("I don't know why she swallowed the fly. Perhaps she'll die.\n");
                break;
            case 8:
                sb.append("I know an old lady who swallowed a horse.\n");
                sb.append("She's dead, of course!\n");
                break;
            default:
                throw new IllegalArgumentException("Verse number out of range");
        }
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