import random

class Character:
    def __init__(self):
        self.strength = self._roll_ability()
        self.dexterity = self._roll_ability()
        self.constitution = self._roll_ability()
        self.intelligence = self._roll_ability()
        self.wisdom = self._roll_ability()
        self.charisma = self._roll_ability()
        self.constitution_modifier = modifier(self.constitution)
        self.hitpoints = 10 + self.constitution_modifier

    def _roll_ability(self):
        rolls = [random.randint(1, 6) for _ in range(4)]
        rolls.sort(reverse=True)
        return sum(rolls[:3])

def modifier(value):
    return (value - 10) // 2