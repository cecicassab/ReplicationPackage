class Animal:
    def __init__(self, name, action=None, next_animal=None):
        self.name = name
        self.action = action
        self.next_animal = next_animal

    def verse(self):
        lines = [f"I know an old lady who swallowed a {self.name}.", self.action]
        if self.next_animal:
            lines.append(self.next_animal.verse())
        lines.append("I don't know why she swallowed the fly. Perhaps she'll die.")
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
        Animal("fly", "Perhaps she'll die.")
    ]

    for i in range(len(animals) - 1):
        animals[i].next_animal = animals[i + 1]

    verses = []
    for i in range(start_verse - 1, end_verse):
        verses.append(animals[i].verse())

    return "\n\n".join(verses)