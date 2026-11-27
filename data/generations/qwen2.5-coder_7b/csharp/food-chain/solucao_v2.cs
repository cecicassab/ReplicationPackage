public static class FoodChain
{
    private static readonly string[] Animals = { "fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse" };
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
        for (int i = startVerse; i <= endVerse; i++)
        {
            result.AppendLine(ComposeVerse(i));
        }
        return result.ToString();
    }

    private static string ComposeVerse(int verseNumber)
    {
        var verse = new System.Text.StringBuilder();
        for (int i = 0; i < verseNumber; i++)
        {
            verse.AppendLine(string.Format(Verses[0], Animals[i]));
            if (i > 0)
            {
                verse.AppendLine(string.Format(Verses[1], Animals[i]));
                for (int j = i - 1; j >= 0; j--)
                {
                    verse.AppendLine(string.Format(Verses[2], Animals[j + 1], Animals[j]));
                }
                verse.AppendLine(Verses[3]);
            }
        }
        return verse.ToString();
    }
}