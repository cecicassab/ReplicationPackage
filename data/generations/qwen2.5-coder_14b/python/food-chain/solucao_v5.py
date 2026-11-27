class Animal:
    def __init__(self, name, verse, next_animal=None):
        self.name = name
        self.verse = verse
        self.next_animal = next_animal

    def recite(self):
        lines = [self.verse]
        if self.next_animal:
            lines.extend(self.next_animal.recite())
        return lines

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

    start_index = len(animals) - start_verse
    end_index = len(animals) - end_verse

    result = []
    for i in range(start_index, end_index + 1):
        result.extend(animals[i].recite())
        if i != end_index:
            result.append("")  # Add a blank line between verses

    return result