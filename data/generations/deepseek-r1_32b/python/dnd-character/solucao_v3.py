import random

def modifier(value):
    return (value - 10) // 2

class Character:
    def __init__(self):
        abilities = ['strength', 'dexterity', 'constitution', 'intelligence', 'wisdom', 'charisma']
        for ability in abilities:
            dice = [random.randint(1, 6) for _ in range(4)]
            dice_sorted = sorted(dice)
            score = sum(dice_sorted[1:])
            setattr(self, ability, score)
        self.constitution_modifier = modifier(self.constitution)
        self.hitpoints = 10 + self.constitution_modifier