public static class FoodChain
{
    private static readonly string[] Animals = {
        "fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"
    };

    private static readonly string[] SpecialLines = {
        "",
        "It wriggled and jiggled and tickled inside her.",
        "How absurd to swallow a bird!",
        "Imagine that, to swallow a cat!",
        "What a hog, to swallow a dog!",
        "Just opened her throat and swallowed a goat!",
        "I don't know how she swallowed a cow!",
        "She's dead, of course!"
    };

    private static readonly string[] Ending = {
        "I don't know why she swallowed the fly. Perhaps she'll die."
    };

    public static string Recite(int verseNumber)
    {
        return Recite(verseNumber, verseNumber);
    }

    public static string Recite(int startVerse, int endVerse)
    {
        var result = new List<string>();

        for (int i = startVerse - 1; i < endVerse; i++)
        {
            result.Add($"I know an old lady who swallowed a {Animals[i]}.");
            if (SpecialLines[i] != "")
            {
                result.Add(SpecialLines[i]);
            }

            if (Animals[i] == "horse")
            {
                continue;
            }

            for (int j = i; j > 0; j--)
            {
                result.Add($"She swallowed the {Animals[j]} to catch the {Animals[j - 1]}{(j == 1 ? " that " + SpecialLines[j - 1] : "")}.");
            }

            result.AddRange(Ending);
            result.Add("");
        }

        return string.Join("\n", result).Trim();
    }
}