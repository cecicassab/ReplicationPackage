class Animal:
    def __init__(self, name, verse, next_animal=None):
        self.name = name
        self.verse = verse
        self.next_animal = next_animal

    def get_verse(self):
        lines = [self.verse]
        if self.next_animal:
            lines.append(self.next_animal.get_verse())
        return "\n".join(lines)


def recite(start_verse, end_verse):
    animals = [
        Animal("horse", "She's dead, of course!"),
        Animal("cow", "I don't know how she swallowed a cow!"),
        Animal("goat", "Just opened her throat and swallowed a goat!"),
        Animal("dog", "What a hog, to swallow a dog!"),
        Animal("cat", "Imagine that, to swallow a cat!"),
        Animal("bird", "How absurd to swallow a bird!"),
        Animal("spider", "It wriggled and jiggled and tickled inside her."),
        Animal("fly", "I don't know why she swallowed the fly. Perhaps she'll die.")
    ]

    for i in range(len(animals) - 1):
        animals[i].next_animal = animals[i + 1]

    verses = []
    for i in range(start_verse - 1, end_verse):
        verses.append(f"I know an old lady who swallowed a {animals[i].name}.")
        verses.append(animals[i].get_verse())

    return "\n\n".join(verses)