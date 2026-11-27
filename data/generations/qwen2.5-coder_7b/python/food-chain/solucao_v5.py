def recite(start_verse, end_verse):
    verses = [
        "fly",
        "spider",
        "bird",
        "cat",
        "dog",
        "goat",
        "cow",
        "horse"
    ]
    lyrics = []
    for i in range(start_verse - 1, end_verse):
        verse = f"I know an old lady who swallowed a {verses[i]}.\n"
        if i == 0:
            verse += "I don't know why she swallowed the fly. Perhaps she'll die.\n"
        else:
            for j in range(i, 0, -1):
                verse += f"She swallowed the {verses[j]} to catch the {verses[j-1]} that {['wriggled and jiggled and tickled inside her', 'Imagine that', 'What a hog', 'Just opened her throat and swallowed a', 'I don\'t know how she swallowed a'][j-1] if j != 1 else ''}.\n"
            verse += "I don't know why she swallowed the fly. Perhaps she'll die.\n"
        lyrics.append(verse)
    return lyrics