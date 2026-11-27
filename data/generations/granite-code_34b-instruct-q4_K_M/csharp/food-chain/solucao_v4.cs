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
            var previousVerse = verseNumber - 1;
            var previousLyrics = Recite(previousVerse);
            var previousLyricsArray = previousLyrics.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.None);

            if (verseNumber == 2)
            {
                lyrics.Add("I know an old lady who swallowed a " + spider + ".");
                lyrics.Add("It wriggled and jiggled and tickled inside her.");
                lyrics.Add("She swallowed the " + spider + " to catch the " + fly + ".");
                lyrics.Add("I don't know why she swallowed the " + fly + ". Perhaps she'll die.");
            }
            else
            {
                var previousLyricsLength = previousLyricsArray.Length;
                var previousLyricsLastLine = previousLyricsArray[previousLyricsLength - 1];
                var previousLyricsSecondtolastLine = previousLyricsArray[previousLyricsLength - 2];

                if (previousLyricsLastLine.Contains(fly))
                {
                    var previousLyricsThirdtolastLine = previousLyricsArray[previousLyricsLength - 3];
                    var previousLyricsFourtolastLine = previousLyricsArray[previousLyricsLength - 4];

                    if (previousLyricsSecondtolastLine.Contains(spider))
                    {
                        lyrics.Add("I know an old lady who swallowed a " + bird + ".");
                        lyrics.Add("How absurd to swallow a " + bird + "!");
                        lyrics.Add("She swallowed the " + bird + " to catch the " + spider + " that wriggled and jiggled and tickled inside her.");
                        lyrics.Add(previousLyricsThirdtolastLine);
                        lyrics.Add(previousLyricsFourtolastLine);
                    }
                    else if (previousLyricsSecondtolastLine.Contains(bird))
                    {
                        lyrics.Add("I know an old lady who swallowed a " + cat + ".");
                        lyrics.Add("Imagine that, to swallow a " + cat + "!");
                        lyrics.Add("She swallowed the " + cat + " to catch the " + bird + ".");
                        lyrics.Add(previousLyricsThirdtolastLine);
                        lyrics.Add(previousLyricsFourtolastLine);
                    }
                    else if (previousLyricsSecondtolastLine.Contains(cat))
                    {
                        lyrics.Add("I know an old lady who swallowed a " + dog + ".");
                        lyrics.Add("What a hog, to swallow a " + dog + "!");
                        lyrics.Add("She swallowed the " + dog + " to catch the " + cat + ".");
                        lyrics.Add(previousLyricsThirdtolastLine);
                        lyrics.Add(previousLyricsFourtolastLine);
                    }
                    else if (previousLyricsSecondtolastLine.Contains(dog))
                    {
                        lyrics.Add("I know an old lady who swallowed a " + goat + ".");
                        lyrics.Add("Just opened her throat and swallowed a " + goat + "!");
                        lyrics.Add("She swallowed the " + goat + " to catch the " + dog + ".");
                        lyrics.Add(previousLyricsThirdtolastLine);
                        lyrics.Add(previousLyricsFourtolastLine);
                    }
                    else if (previousLyricsSecondtolastLine.Contains(goat))
                    {
                        lyrics.Add("I know an old lady who swallowed a " + cow + ".");
                        lyrics.Add("I don't know how she swallowed a " + cow + "!");
                        lyrics.Add("She swallowed the " + cow + " to catch the " + goat + ".");
                        lyrics.Add(previousLyricsThirdtolastLine);
                        lyrics.Add(previousLyricsFourtolastLine);
                    }
                    else if (previousLyricsSecondtolastLine.Contains(cow))
                    {
                        lyrics.Add("I know an old lady who swallowed a " + horse + ".");
                        lyrics.Add("She's dead, of course!");
                    }
                }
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