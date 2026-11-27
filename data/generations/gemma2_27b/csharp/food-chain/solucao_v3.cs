public static class FoodChain
{
    private static readonly string[] Animals = { "fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse" };
    private static readonly string[] Actions = { "swallowed the", "caught the" };

    public static string Recite(int verseNumber)
    {
        if (verseNumber < 1 || verseNumber > Animals.Length)
        {
            throw new ArgumentOutOfRangeException("Verse number must be between 1 and " + Animals.Length);
        }

        string verse = $"I know an old lady who {Actions[0]} a {Animals[verseNumber - 1]}.\n";
        if (verseNumber == 1)
        {
            verse += "I don't know why she swallowed the fly. Perhaps she'll die.";
        }
        else
        {
            verse += GetReason(verseNumber);
        }
        return verse;
    }

    public static string Recite(int startVerse, int endVerse)
    {
        string song = "";
        for (int i = startVerse; i <= endVerse; i++)
        {
            song += Recite(i) + "\n\n";
        }
        return song.Trim();
    }

    private static string GetReason(int verseNumber)
    {
        string reason = "She swallowed the ";
        for (int i = verseNumber - 1; i > 0; i--)
        {
            reason += Animals[i - 1] + " to catch the ";
        }
        reason += Animals[0] + ".\n";
        reason += "I don't know why she swallowed the fly. Perhaps she'll die.";
        return reason;
    }
}