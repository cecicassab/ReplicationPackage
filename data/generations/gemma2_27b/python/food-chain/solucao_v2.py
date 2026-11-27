def recite(start_verse, end_verse):
    animals = ["fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"]
    verses = []
    for verse_num in range(start_verse, end_verse + 1):
        verse = f"I know an old lady who swallowed a {animals[verse_num - 1]}.\n"
        if verse_num == 1:
            verse += "I don't know why she swallowed the fly. Perhaps she'll die.\n"
        else:
            verse += f"It {('wriggled and jiggled and tickled inside her.\n' if verse_num == 2 else '')}"
            verse += f"She swallowed the {animals[verse_num - 1]} to catch the {animals[verse_num - 2]}.\n"
            previous_verses = recite(1, verse_num - 1)
            verse += "".join(previous_verses)
            verse += "I don't know why she swallowed the fly. Perhaps she'll die.\n"
        verses.append(verse)
    return verses