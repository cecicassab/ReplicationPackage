public static class FoodChain
{
    private static readonly string[] Animals = { "fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse" };
    private static readonly string[] Actions = { "wiggled and jiggled and tickled inside her", "Imagine that, to swallow a", "How absurd to swallow a", "What a hog, to swallow a", "Just opened her throat and swallowed a", "I don't know how she swallowed a" };
    private static readonly string[] Causes = { "to catch the fly", "that wriggled and jiggled and tickled inside her", "to catch the spider that wriggled and jiggled and tickled inside her", "to catch the bird", "to catch the cat", "to catch the dog", "to catch the goat", "of course!" };

    public static string Recite(int verseNumber)
    {
        return Recite(verseNumber, verseNumber);
    }

    public static string Recite(int startVerse, int endVerse)
    {
        var result = new System.Text.StringBuilder();
        for (int i = startVerse; i <= endVerse; i++)
        {
            result.Append(ComposeVerse(i));
            if (i < endVerse)
            {
                result.Append("\n");
            }
        }
        return result.ToString();
    }

    private static string ComposeVerse(int verseNumber)
    {
        var result = new System.Text.StringBuilder();
        result.Append($"I know an old lady who swallowed a {Animals[verseNumber - 1]}.\n");
        if (verseNumber == 1)
        {
            result.Append("I don't know why she swallowed the fly. Perhaps she'll die.\n");
        }
        else
        {
            for (int j = verseNumber - 1; j > 0; j--)
            {
                result.Append($"She swallowed the {Animals[verseNumber - 1]} to {Causes[j - 1]}.\n");
                if (j > 1)
                {
                    result.Append($"She swallowed the {Animals[j - 1]} to catch the {Animals[j - 2]} that {Actions[j - 2]}.\n");
                }
            }
            result.Append($"I don't know why she swallowed the fly. Perhaps she'll die.\n");
        }
        return result.ToString();
    }
}