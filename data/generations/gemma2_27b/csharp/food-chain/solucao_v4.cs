public static class FoodChain
{
    private static readonly string[] Animals = { "fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse" };
    private static readonly string[] Actions = { "swallowed", "caught" };

    public static string Recite(int verseNumber)
    {
        if (verseNumber < 1 || verseNumber > Animals.Length)
        {
            throw new ArgumentOutOfRangeException(nameof(verseNumber));
        }

        string verse = $"I know an old lady who {Actions[0]} a {Animals[verseNumber - 1]}.\n";
        if (verseNumber == 1)
        {
            verse += "I don't know why she swallowed the fly. Perhaps she'll die.";
        }
        else
        {
            verse += $"It {GetActionDescription(verseNumber)} and {GetActionDescription(verseNumber - 1)} inside her.\n";
            for (int i = verseNumber - 2; i >= 0; i--)
            {
                verse += $"She {Actions[0]} the {Animals[i]} to {Actions[1]} the {Animals[i + 1]}.\n";
            }
            verse += $"She {Actions[0]} the {Animals[0]} to catch the {Animals[1]}.\n";
            verse += "I don't know why she swallowed the fly. Perhaps she'll die.";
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

    private static string GetActionDescription(int animalIndex)
    {
        return animalIndex == 0 ? "wriggled and jiggled and tickled" : "swallowed";
    }
}