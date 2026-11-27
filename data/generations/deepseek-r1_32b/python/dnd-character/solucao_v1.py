import random

class Character:
    def __init__(self):
        self.strength = self.roll_ability()
        self.dexterity = self.roll_ability()
        self.constitution = self.roll_ability()
        self.intelligence = self.roll_ability()
        self.wisdom = self.roll_ability()
        self.charisma = self.roll_ability()
        const_mod = modifier(self.constitution)
        self.hitpoints = 10 + const_mod

    def roll_ability(self):
        dice = [random.randint(1, 6) for _ in range(4)]
        dice.sort()
        return sum(dice[1:])

def modifier(value):
    return (value - 10) // 2