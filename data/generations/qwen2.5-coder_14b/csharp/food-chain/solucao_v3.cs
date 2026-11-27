using System;
using System.Collections.Generic;

public static class FoodChain
{
    private static readonly Dictionary<int, string> Animals = new Dictionary<int, string>
    {
        { 1, "fly" },
        { 2, "spider" },
        { 3, "bird" },
        { 4, "cat" },
        { 5, "dog" },
        { 6, "goat" },
        { 7, "cow" },
        { 8, "horse" }
    };

    private static readonly Dictionary<int, string> AdditionalLines = new Dictionary<int, string>
    {
        { 2, "It wriggled and jiggled and tickled inside her." },
        { 3, "How absurd to swallow a bird!" },
        { 4, "Imagine that, to swallow a cat!" },
        { 5, "What a hog, to swallow a dog!" },
        { 6, "Just opened her throat and swallowed a goat!" },
        { 7, "I don't know how she swallowed a cow!" },
        { 8, "She's dead, of course!" }
    };

    public static string Recite(int verseNumber)
    {
        return Recite(verseNumber, verseNumber);
    }

    public static string Recite(int startVerse, int endVerse)
    {
        var result = new List<string>();

        for (int i = startVerse; i <= endVerse; i++)
        {
            result.Add($"I know an old lady who swallowed a {Animals[i]}.");
            if (AdditionalLines.ContainsKey(i))
            {
                result.Add(AdditionalLines[i]);
            }

            for (int j = i - 1; j > 0; j--)
            {
                if (j == 2)
                {
                    result.Add($"She swallowed the {Animals[j]} to catch the {Animals[j]} that wriggled and jiggled and tickled inside her.");
                }
                else
                {
                    result.Add($"She swallowed the {Animals[j]} to catch the {Animals[j + 1]}.");
                }
            }

            if (i != 8)
            {
                result.Add("I don't know why she swallowed the fly. Perhaps she'll die.");
            }

            if (i != endVerse)
            {
                result.Add(string.Empty);
            }
        }

        return string.Join(Environment.NewLine, result);
    }
}