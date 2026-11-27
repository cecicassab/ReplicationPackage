class Animal:
    def __init__(self, name, line=None, prev=None):
        self.name = name
        self.line = line
        self.prev = prev

    def get_lines(self):
        lines = []
        if self.line:
            lines.append(self.line)
        if self.prev:
            lines.extend(self.prev.get_lines())
        return lines

def recite(start_verse, end_verse):
    animals = [
        Animal("fly", "I don't know why she swallowed the fly. Perhaps she'll die."),
        Animal("spider", "It wriggled and jiggled and tickled inside her.", animals[-1]),
        Animal("bird", "How absurd to swallow a bird!", animals[-1]),
        Animal("cat", "Imagine that, to swallow a cat!", animals[-1]),
        Animal("dog", "What a hog, to swallow a dog!", animals[-1]),
        Animal("goat", "Just opened her throat and swallowed a goat!", animals[-1]),
        Animal("cow", "I don't know how she swallowed a cow!", animals[-1]),
        Animal("horse", "She's dead, of course!")
    ]

    verses = []
    for i in range(start_verse - 1, end_verse):
        verse = [f"I know an old lady who swallowed a {animals[i].name}."]
        verse.extend(animals[i].get_lines())
        verses.append("\n".join(verse))

    return "\n\n".join(verses)