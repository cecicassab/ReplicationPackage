using System;
using System.Collections.Generic;
using System.Linq;

public static class FoodChain
{
    private static readonly string[] Animals = {
        "fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"
    };

    private static readonly string[] Verses = {
        "I know an old lady who swallowed a {0}.",
        "It wriggled and jiggled and tickled inside her.",
        "She swallowed the {0} to catch the {1}.",
        "I don't know why she swallowed the {0}. Perhaps she'll die."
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
            result.Add(ComposeVerse(i));
        }

        return string.Join("\n", result);
    }

    private static string ComposeVerse(int index)
    {
        var verse = new List<string>();
        verse.Add(string.Format(Verses[0], Animals[index]));

        if (index > 0)
        {
            for (int j = index; j > 0; j--)
            {
                verse.Add(string.Format(Verses[2], Animals[j], Animals[j - 1]));
            }

            verse.Add(Verses[1]);
        }

        verse.Add(Verses[3]);
        return string.Join("\n", verse);
    }
}