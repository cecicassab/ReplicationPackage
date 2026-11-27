class FoodChain {

    String[] animals = {"fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"};
    String[] reasons = {"Perhaps she'll die.", "I don't know why she swallowed the fly. Perhaps she'll die."};

    String verse(int verse) {
        StringBuilder sb = new StringBuilder();
        sb.append("I know an old lady who swallowed a ").append(animals[verse - 1]).append(".\n");
        if (verse == 1) {
            sb.append(reasons[0]);
        } else {
            sb.append("It ").append(getAnimalAction(verse - 1)).append(" and ").append(getAnimalAction(verse - 1)).append(" inside her.\n");
            sb.append("She swallowed the ").append(animals[verse - 1]).append(" to catch the ").append(animals[verse - 2]).append(".\n");
            sb.append(reasons[1]);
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

    String getAnimalAction(int index) {
        switch (index) {
            case 0:
                return "flew";
            case 1:
                return "wriggled and jiggled and tickled";
            case 2:
                return "sang";
            case 3:
                return "meowed";
            case 4:
                return "barked";
            case 5:
                return "bleated";
            case 6:
                return "mooed";
            case 7:
                return "neighs";
            default:
                return "";
        }
    }
}