import random

class Character:
    def __init__(self):
        self.abilities = {
            'strength': self.roll_ability(),
            'dexterity': self.roll_ability(),
            'constitution': self.roll_ability(),
            'intelligence': self.roll_ability(),
            'wisdom': self.roll_ability(),
            'charisma': self.roll_ability()
        }
        self.hitpoints = 10 + modifier(self.abilities['constitution'])

    def roll_ability(self):
        rolls = sorted([random.randint(1, 6) for _ in range(4)])
        return sum(rolls[1:])

def modifier(value):
    return (value - 10) // 2