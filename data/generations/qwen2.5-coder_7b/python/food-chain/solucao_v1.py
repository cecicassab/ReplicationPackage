def recite(start_verse, end_verse):
    verses = [
        "fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"
    ]
    reasons = [
        "Perhaps she'll die.",
        "It wriggled and jiggled and tickled inside her.",
        "How absurd to swallow a bird!",
        "Imagine that, to swallow a cat!",
        "What a hog, to swallow a dog!",
        "Just opened her throat and swallowed a goat!",
        "I don't know how she swallowed a cow!",
        "She's dead, of course!"
    ]
    result = []
    for i in range(start_verse - 1, end_verse):
        result.append(f"I know an old lady who swallowed a {verses[i]}.\n")
        if i > 0:
            result.append(reasons[i])
            for j in range(i - 1, -1, -1):
                result.append(f"She swallowed the {verses[i]} to catch the {verses[j]}.\n")
        result.append("I don't know why she swallowed the fly. Perhaps she'll die.\n")
    return result