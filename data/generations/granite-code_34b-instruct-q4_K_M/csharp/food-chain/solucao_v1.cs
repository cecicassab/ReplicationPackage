public static class FoodChain
{
    public static string Recite(int verseNumber)
    {
        var lyrics = new List<string>();
        var fly = "fly";
        var spider = "spider";
        var bird = "bird";
        var cat = "cat";
        var dog = "dog";
        var goat = "goat";
        var cow = "cow";
        var horse = "horse";

        if (verseNumber == 8)
        {
            horse = "She's dead, of course!";
        }

        if (verseNumber > 8)
        {
            fly = "I don't know why she swallowed the fly. Perhaps she'll die.";
        }

        if (verseNumber > 2)
        {
            spider = "It wriggled and jiggled and tickled inside her.";
        }

        if (verseNumber > 3)
        {
            bird = "How absurd to swallow a bird!";
        }

        if (verseNumber > 4)
        {
            cat = "Imagine that, to swallow a cat!";
        }

        if (verseNumber > 5)
        {
            dog = "What a hog, to swallow a dog!";
        }

        if (verseNumber > 6)
        {
            goat = "Just opened her throat and swallowed a goat!";
        }

        if (verseNumber > 7)
        {
            cow = "I don't know how she swallowed a cow!";
        }

        lyrics.Add(string.Format("I know an old lady who swallowed a {0}.", fly));
        lyrics.Add(string.Format("{0}", fly));

        if (verseNumber > 2)
        {
            lyrics.Add(string.Format("I know an old lady who swallowed a {0}.", spider));
            lyrics.Add(string.Format("{0}", spider));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", spider, fly));
            lyrics.Add(string.Format("{0}", fly));
        }

        if (verseNumber > 3)
        {
            lyrics.Add(string.Format("I know an old lady who swallowed a {0}.", bird));
            lyrics.Add(string.Format("{0}", bird));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", bird, spider));
            lyrics.Add(string.Format("{0}", spider));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", spider, fly));
            lyrics.Add(string.Format("{0}", fly));
        }

        if (verseNumber > 4)
        {
            lyrics.Add(string.Format("I know an old lady who swallowed a {0}.", cat));
            lyrics.Add(string.Format("{0}", cat));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", cat, bird));
            lyrics.Add(string.Format("{0}", bird));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", bird, spider));
            lyrics.Add(string.Format("{0}", spider));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", spider, fly));
            lyrics.Add(string.Format("{0}", fly));
        }

        if (verseNumber > 5)
        {
            lyrics.Add(string.Format("I know an old lady who swallowed a {0}.", dog));
            lyrics.Add(string.Format("{0}", dog));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", dog, cat));
            lyrics.Add(string.Format("{0}", cat));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", cat, bird));
            lyrics.Add(string.Format("{0}", bird));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", bird, spider));
            lyrics.Add(string.Format("{0}", spider));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", spider, fly));
            lyrics.Add(string.Format("{0}", fly));
        }

        if (verseNumber > 6)
        {
            lyrics.Add(string.Format("I know an old lady who swallowed a {0}.", goat));
            lyrics.Add(string.Format("{0}", goat));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", goat, dog));
            lyrics.Add(string.Format("{0}", dog));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", dog, cat));
            lyrics.Add(string.Format("{0}", cat));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", cat, bird));
            lyrics.Add(string.Format("{0}", bird));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", bird, spider));
            lyrics.Add(string.Format("{0}", spider));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", spider, fly));
            lyrics.Add(string.Format("{0}", fly));
        }

        if (verseNumber > 7)
        {
            lyrics.Add(string.Format("I know an old lady who swallowed a {0}.", cow));
            lyrics.Add(string.Format("{0}", cow));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", cow, goat));
            lyrics.Add(string.Format("{0}", goat));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", goat, dog));
            lyrics.Add(string.Format("{0}", dog));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", dog, cat));
            lyrics.Add(string.Format("{0}", cat));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", cat, bird));
            lyrics.Add(string.Format("{0}", bird));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", bird, spider));
            lyrics.Add(string.Format("{0}", spider));
            lyrics.Add(string.Format("She swallowed the {0} to catch the {1}.", spider, fly));
            lyrics.Add(string.Format("{0}", fly));
        }

        if (verseNumber > 8)
        {
            lyrics.Add(string.Format("I know an old lady who swallowed a {0}.", horse));
            lyrics.Add(string.Format("{0}", horse));
        }

        return string.Join("\n", lyrics);
    }

    public static string Recite(int startVerse, int endVerse)
    {
        var lyrics = new List<string>();

        for (var i = startVerse; i <= endVerse; i++)
        {
            lyrics.Add(Recite(i));
        }

        return string.Join("\n", lyrics);
    }
}