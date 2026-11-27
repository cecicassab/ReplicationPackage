class FoodChain {

    String verse(int verse) {
        String[] animals = {"fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"};
        String[] actions = {"swallowed the", "caught the"};
        StringBuilder sb = new StringBuilder();
        sb.append("I know an old lady who swallowed a ").append(animals[verse - 1]).append(".\n");
        if (verse == 1) {
            sb.append("I don't know why she swallowed the ").append(animals[verse - 1]).append(". Perhaps she'll die.\n");
        } else {
            sb.append("It ").append(getAnimalAction(verse)).append(" inside her.\n");
            for (int i = verse - 1; i > 0; i--) {
                sb.append("She swallowed the ").append(animals[i]).append(" to ").append(actions[0]).append(" ").append(animals[i - 1]).append(" that ").append(getAnimalAction(i)).append(".\n");
            }
            sb.append("I don't know why she swallowed the ").append(animals[0]).append(". Perhaps she'll die.\n");
        }
        return sb.toString();
    }

    String verses(int startVerse, int endVerse) {
        StringBuilder sb = new StringBuilder();
        for (int i = startVerse; i <= endVerse; i++) {
            sb.append(verse(i)).append("\n");
        }
        return sb.toString();
    }

    private String getAnimalAction(int verse) {
        if (verse == 1) {
            return "tickled inside her";
        } else {
            return "wriggled and jiggled and tickled inside her";
        }
    }
}