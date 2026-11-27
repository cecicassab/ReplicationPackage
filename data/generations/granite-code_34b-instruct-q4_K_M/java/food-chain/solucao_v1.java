class FoodChain {

    String verse(int verse) {
        if (verse == 1) {
            return "I know an old lady who swallowed a fly.\n" +
                    "I don't know why she swallowed the fly. Perhaps she'll die.\n";
        }
        String result = "";
        for (int i = verse; i > 0; i--) {
            if (i == 1) {
                result += "She swallowed the " + getPluralizedWord(i - 1, "spider") + " to catch the fly.\n";
            } else if (i == 2) {
                result += "She swallowed the fly.\n";
            } else {
                result += "She swallowed the " + getPluralizedWord(i - 1, "spider") + " to catch the " + getPluralizedWord(i - 2, "fly") + ".\n";
            }
            if (i == verse) {
                result += "I don't know why she swallowed the fly. Perhaps she'll die.\n";
            }
        }
        return result;
    }

    String verses(int startVerse, int endVerse) {
        String result = "";
        for (int i = startVerse; i <= endVerse; i++) {
            result += verse(i);
            if (i != endVerse) {
                result += "\n";
            }
        }
        return result;
    }

    private String getPluralizedWord(int number, String word) {
        if (number == 1) {
            return word;
        }
        return word + "s";
    }

}