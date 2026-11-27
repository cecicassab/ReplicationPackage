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
        if i > 0:
            verse += "It wriggled and jiggled and tickled inside her.\n"
            for j in range(i - 1, -1, -1):
                verse += f"She swallowed the {verses[j]} to catch the {verses[j + 1]}.\n"
        verse += "I don't know why she swallowed the fly. Perhaps she'll die.\n"
        lyrics.append(verse)
    
    return lyrics