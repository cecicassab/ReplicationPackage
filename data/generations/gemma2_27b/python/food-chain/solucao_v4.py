def recite(start_verse, end_verse):
    animals = ["fly", "spider", "bird", "cat", "dog", "goat", "cow", "horse"]
    verbs = ["swallowed", "caught"]
    
    def verse(n):
        lines = [f"I know an old lady who swallowed a {animals[n-1]}.\n"]
        if n == 1:
            lines.append("I don't know why she swallowed the fly. Perhaps she'll die.\n")
        else:
            lines.append(f"It {verbs[n%2]} and {verbs[n%2]} and {verbs[n%2]} inside her.\n")
            for i in range(n-1, 0, -1):
                lines.append(f"She swallowed the {animals[i-1]} to catch the {animals[i-2]}.\n")
            lines.append("I don't know why she swallowed the fly. Perhaps she'll die.\n")
        return lines

    lyrics = []
    for i in range(start_verse, end_verse + 1):
        lyrics.extend(verse(i))
    return lyrics