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

        if (verseNumber == 1)
        {
            lyrics.Add("I know an old lady who swallowed a " + fly + ".");
            lyrics.Add("I don't know why she swallowed the " + fly + ". Perhaps she'll die.");
        }
        else
        {
            var previousLyrics = Recite(verseNumber - 1);
            var previousVerse = previousLyrics.First().Replace("I know an old lady who swallowed a ", string.Empty);

            if (previousVerse == fly)
            {
                lyrics.Add("I know an old lady who swallowed a " + spider + ".");
                lyrics.Add("It wriggled and jiggled and tickled inside her.");
                lyrics.Add("She swallowed the " + spider + " to catch the " + fly + ".");
                lyrics.Add("I don't know why she swallowed the " + fly + ". Perhaps she'll die.");
            }
            else if (previousVerse == spider)
            {
                lyrics.Add("I know an old lady who swallowed a " + bird + ".");
                lyrics.Add("How absurd to swallow a " + bird + "!");
                lyrics.Add("She swallowed the " + bird + " to catch the " + spider + " that wriggled and jiggled and tickled inside her.");
                lyrics.Add("She swallowed the " + spider + " to catch the " + fly + ".");
                lyrics.Add("I don't know why she swallowed the " + fly + ". Perhaps she'll die.");
            }
            else if (previousVerse == bird)
            {
                lyrics.Add("I know an old lady who swallowed a " + cat + ".");
                lyrics.Add("Imagine that, to swallow a " + cat + "!");
                lyrics.Add("She swallowed the " + cat + " to catch the " + bird + ".");
                lyrics.Add("She swallowed the " + bird + " to catch the " + spider + " that wriggled and jiggled and tickled inside her.");
                lyrics.Add("She swallowed the " + spider + " to catch the " + fly + ".");
                lyrics.Add("I don't know why she swallowed the " + fly + ". Perhaps she'll die.");
            }
            else if (previousVerse == cat)
            {
                lyrics.Add("I know an old lady who swallowed a " + dog + ".");
                lyrics.Add("What a hog, to swallow a " + dog + "!");
                lyrics.Add("She swallowed the " + dog + " to catch the " + cat + ".");
                lyrics.Add("She swallowed the " + cat + " to catch the " + bird + ".");
                lyrics.Add("She swallowed the " + bird + " to catch the " + spider + " that wriggled and jiggled and tickled inside her.");
                lyrics.Add("She swallowed the " + spider + " to catch the " + fly + ".");
                lyrics.Add("I don't know why she swallowed the " + fly + ". Perhaps she'll die.");
            }
            else if (previousVerse == dog)
            {
                lyrics.Add("I know an old lady who swallowed a " + goat + ".");
                lyrics.Add("Just opened her throat and swallowed a " + goat + "!");
                lyrics.Add("She swallowed the " + goat + " to catch the " + dog + ".");
                lyrics.Add("She swallowed the " + dog + " to catch the " + cat + ".");
                lyrics.Add("She swallowed the " + cat + " to catch the " + bird + ".");
                lyrics.Add("She swallowed the " + bird + " to catch the " + spider + " that wriggled and jiggled and tickled inside her.");
                lyrics.Add("She swallowed the " + spider + " to catch the " + fly + ".");
                lyrics.Add("I don't know why she swallowed the " + fly + ". Perhaps she'll die.");
            }
            else if (previousVerse == goat)
            {
                lyrics.Add("I know an old lady who swallowed a " + cow + ".");
                lyrics.Add("I don't know how she swallowed a " + cow + "!");
                lyrics.Add("She swallowed the " + cow + " to catch the " + goat + ".");
                lyrics.Add("She swallowed the " + goat + " to catch the " + dog + ".");
                lyrics.Add("She swallowed the " + dog + " to catch the " + cat + ".");
                lyrics.Add("She swallowed the " + cat + " to catch the " + bird + ".");
                lyrics.Add("She swallowed the " + bird + " to catch the " + spider + " that wriggled and jiggled and tickled inside her.");
                lyrics.Add("She swallowed the " + spider + " to catch the " + fly + ".");
                lyrics.Add("I don't know why she swallowed the " + fly + ". Perhaps she'll die.");
            }
            else if (previousVerse == cow)
            {
                lyrics.Add("I know an old lady who swallowed a " + horse + ".");
                lyrics.Add("She's dead, of course!");
            }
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