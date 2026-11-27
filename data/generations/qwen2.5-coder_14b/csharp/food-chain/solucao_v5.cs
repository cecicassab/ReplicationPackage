using System;
using System.Collections.Generic;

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

    private static readonly string[] AdditionalLines = {
        "",
        "It wriggled and jiggled and tickled inside her.",
        "How absurd to swallow a bird!",
        "Imagine that, to swallow a cat!",
        "What a hog, to swallow a dog!",
        "Just opened her throat and swallowed a goat!",
        "I don't know how she swallowed a cow!",
        "She's dead, of course!"
    };

    private static readonly string[] CumulativeLines = {
        "",
        "She swallowed the spider to catch the fly.",
        "She swallowed the bird to catch the spider that wriggled and jiggled and tickled inside her.",
        "She swallowed the cat to catch the bird.",
        "She swallowed the dog to catch the cat.",
        "She swallowed the goat to catch the dog.",
        "She swallowed the cow to catch the goat.",
        ""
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
            result.Add(AdditionalLines[i]);

            if (i > 0)
            {
                for (int j = i; j > 0; j--)
                {
                    result.Add(CumulativeLines[j]);
                }
                result.Add("I don't know why she swallowed the fly. Perhaps she'll die.");
            }

            if (i < endVerse - 1)
            {
                result.Add(""); // Add a blank line between verses
            }
        }

        return string.Join(Environment.NewLine, result);
    }
}