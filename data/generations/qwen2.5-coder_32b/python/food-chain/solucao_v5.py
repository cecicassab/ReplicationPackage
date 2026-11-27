def recite(start_verse, end_verse):
    animals = [
        ("fly", ""),
        ("spider", "It wriggled and jiggled and tickled inside her."),
        ("bird", "How absurd to swallow a bird!"),
        ("cat", "Imagine that, to swallow a cat!"),
        ("dog", "What a hog, to swallow a dog!"),
        ("goat", "Just opened her throat and swallowed a goat!"),
        ("cow", "I don't know how she swallowed a cow!"),
        ("horse", "She's dead, of course!")
    ]
    
    def verse(n):
        lines = [f"I know an old lady who swallowed a {animals[n][0]}."]
        if animals[n][1]:
            lines.append(animals[n][1])
        if n == 7:
            return "\n".join(lines)
        for i in range(n, 0, -1):
            if i == 2:
                lines.append(f"She swallowed the {animals[i][0]} to catch the {animals[i-1][0]} that {animals[i-1][1].split(' ')[1]} {animals[i-1][1].split(' ')[2]} {animals[i-1][1].split(' ')[3]} inside her.")
            else:
                lines.append(f"She swallowed the {animals[i][0]} to catch the {animals[i-1][0]}.")
        lines.append("I don't know why she swallowed the fly. Perhaps she'll die.")
        return "\n".join(lines)
    
    return "\n\n".join(verse(i) for i in range(start_verse - 1, end_verse))