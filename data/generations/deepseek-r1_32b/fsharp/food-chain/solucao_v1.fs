let recite start stop =
    let animals = [
        ("fly", "I don't know why she swallowed the fly. Perhaps she'll die.", false);
        ("spider", "It wriggled and jiggled and tickled inside her.", false);
        ("bird", "How absurd to swallow a bird!", false);
        ("cat", "Imagine that, to swallow a cat!", false);
        ("dog", "What a hog, to swallow a dog!", false);
        ("goat", "Just opened her throat and swallowed a goat!", false);
        ("cow", "I don't know how she swallowed a cow!", false);
        ("horse", "She's dead, of course!", true)
    ]

    let buildVerse i =
        if i < 0 || i >= animals.Length then failwith "Invalid verse index"

        let current = animals[i]
        let verseLines = ResizeArray()

        verseLines.Add(sprintf "I know an old lady who swallowed a %s." current.Item1)
        verseLines.Add(current.Item2)

        for k in i downto 1 do
            let currentAnimal = animals[k].Item1
            let prevAnimal = animals[k-1].Item1
            let prevSpecific = animals[k-1].Item2

            let line = sprintf "She swallowed the %s to catch the %s." currentAnimal prevAnimal
            if prevAnimal <> "fly" then
                verseLines.Add(line + " " + prevSpecific)
            else
                verseLines.Add(line)

        if not current.Item3 then
            verseLines.Add(animals[0].Item2)

        verseLines |> List.ofSeq

    let verses = ResizeArray()
    for i in start..stop do
        let verse = buildVerse i
        verses.Add(String.Join("\n", verse))

    verses |> List.ofSeq