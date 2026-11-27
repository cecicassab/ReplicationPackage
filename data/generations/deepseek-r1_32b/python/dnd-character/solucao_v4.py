import random

def modifier(value):
    return (value - 10) // 2

class Character:
    def __init__(self):
        abilities = ['strength', 'dexterity', 'constitution', 'intelligence', 'wisdom', 'charisma']
        for ability in abilities:
            rolls = [random.randint(1, 6) for _ in range(4)]
            total = sum(rolls) - min(rolls)
            setattr(self, ability, total)
        self.hitpoints = 10 + modifier(self.constitution)