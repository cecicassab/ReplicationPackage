def recite(start_verse, end_verse):
    animals = [
        ("fly", "I don't know why she swallowed the fly. Perhaps she'll die."),
        ("spider", "It wriggled and jiggled and tickled inside her."),
        ("bird", "How absurd to swallow a bird!"),
        ("cat", "Imagine that, to swallow a cat!"),
        ("dog", "What a hog, to swallow a dog!"),
        ("goat", "Just opened her throat and swallowed a goat!"),
        ("cow", "I don't know how she swallowed a cow!"),
        ("horse", "She's dead, of course!")
    ]
    
    def verse(n):
        lines = [f"I know an old lady who swallowed a {animals[n-1][0]}.", animals[n-1][1]]
        if n == 8:
            return lines
        for i in range(n-1, 0, -1):
            if i == 2:
                lines.append(f"She swallowed the {animals[i][0]} to catch the {animals[i-1][0]} that {animals[i-1][1].split(' ')[1]} {animals[i-1][1].split(' ')[2]} {animals[i-1][1].split(' ')[3]} inside her.")
            else:
                lines.append(f"She swallowed the {animals[i][0]} to catch the {animals[i-1][0]}.")
        lines.append(animals[0][1])
        return lines
    
    result = []
    for v in range(start_verse, end_verse + 1):
        result.extend(verse(v))
        if v != end_verse:
            result.append("")  # Add a blank line between verses
    return result