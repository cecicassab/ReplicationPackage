class FoodChain {

    String[] animals = {"fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"};
    String[] reasons = {"Perhaps she'll die.", "I don't know why she swallowed the fly. Perhaps she'll die."};
    String[] actions = {"swallowed", "caught"};

    String verse(int verse) {
        StringBuilder sb = new StringBuilder();
        sb.append("I know an old lady who swallowed a ").append(animals[verse - 1]).append(".\n");
        if (verse == 1) {
            sb.append(reasons[0]);
        } else {
            sb.append("It ").append(actions[verse % 2]).append(" and ").append(actions[verse % 2 == 0 ? 1 : 0]).append(" and ").append(actions[verse % 2 == 0 ? 0 : 1]).append(" inside her.\n");
            for (int i = verse - 2; i >= 0; i--) {
                sb.append("She swallowed the ").append(animals[i]).append(" to ").append(actions[verse % 2]).append(" the ").append(animals[i + 1]).append(".\n");
            }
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

}