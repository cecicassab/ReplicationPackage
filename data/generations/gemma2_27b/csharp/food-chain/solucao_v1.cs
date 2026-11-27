public static class FoodChain
{
    private static readonly string[] Animals = { "fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse" };
    private static readonly string[] Actions = { "swallowed the", "caught the" };

    public static string Recite(int verseNumber)
    {
        if (verseNumber < 1 || verseNumber > Animals.Length)
        {
            throw new ArgumentOutOfRangeException("Verse number must be between 1 and 8.");
        }

        string verse = $"I know an old lady who {Actions[0]} a {Animals[verseNumber - 1]}.\n";
        verse += "I don't know why she swallowed the fly. Perhaps she'll die.\n";

        for (int i = verseNumber - 2; i >= 0; i--)
        {
            verse += $"She {Actions[1]} {Animals[i]} that {Actions[0]} and {Animals[i + 1]}.\n";
        }

        if (verseNumber == Animals.Length)
        {
            verse += "She's dead, of course!";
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
        return song;
    }
}