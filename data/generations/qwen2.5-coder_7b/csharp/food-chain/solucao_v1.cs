public static class FoodChain
{
    private static readonly string[] Animals = {
        "fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"
    };

    private static readonly string[] Verses = {
        "I know an old lady who swallowed a {0}.",
        "It wriggled and jiggled and tickled inside her.",
        "She swallowed the {0} to catch the {1}.",
        "I don't know why she swallowed the {1}. Perhaps she'll die."
    };

    public static string Recite(int verseNumber)
    {
        return Recite(verseNumber, verseNumber);
    }

    public static string Recite(int startVerse, int endVerse)
    {
        var result = new System.Text.StringBuilder();
        for (int i = startVerse - 1; i < endVerse; i++)
        {
            result.AppendLine(ComposeVerse(i));
            if (i < endVerse - 1)
            {
                result.AppendLine();
            }
        }
        return result.ToString();
    }

    private static string ComposeVerse(int index)
    {
        var verse = new System.Text.StringBuilder();
        verse.AppendFormat(Verses[0], Animals[index]);
        if (index > 0)
        {
            verse.AppendLine(Verses[1]);
            for (int j = index; j > 0; j--)
            {
                verse.AppendFormat(Verses[2], Animals[j], Animals[j - 1]);
            }
            verse.AppendLine(Verses[3]);
        }
        return verse.ToString();
    }
}