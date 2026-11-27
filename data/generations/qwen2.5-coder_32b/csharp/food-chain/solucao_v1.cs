public static class FoodChain
{
    private static readonly string[] Animals = {
        "fly",
        "spider",
        "bird",
        "cat",
        "dog",
        "goat",
        "cow",
        "horse"
    };

    private static readonly string[] Actions = {
        "",
        "It wriggled and jiggled and tickled inside her.\n",
        "How absurd to swallow a bird!\n",
        "Imagine that, to swallow a cat!\n",
        "What a hog, to swallow a dog!\n",
        "Just opened her throat and swallowed a goat!\n",
        "I don't know how she swallowed a cow!\n",
        ""
    };

    private static readonly string[] Conclusions = {
        "I don't know why she swallowed the fly. Perhaps she'll die.\n",
        "She's dead, of course!\n"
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
            result.Append($"I know an old lady who swallowed a {Animals[i]}.\n");
            result.Append(Actions[i]);

            if (i == Animals.Length - 1)
            {
                result.Append(Conclusions[1]);
            }
            else
            {
                for (int j = i; j > 0; j--)
                {
                    result.Append($"She swallowed the {Animals[j]} to catch the {Animals[j - 1]}");
                    if (j == 1) result.Append(" that wriggled and jiggled and tickled inside her");
                    result.Append(".\n");
                }
                result.Append(Conclusions[0]);
            }

            if (i < endVerse - 1) result.Append("\n");
        }

        return result.ToString();
    }
}