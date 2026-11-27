class Character:
    def __init__(self):
        self.strength = 0
        self.dexterity = 0
        self.constitution = 0
        self.intelligence = 0
        self.wisdom = 0
        self.charisma = 0
        self.hitpoints = 0

    def roll_dice(self):
        from random import randint
        dice = [randint(1, 6) for _ in range(4)]
        dice.sort(reverse=True)
        return sum(dice[0:3])

    def assign_abilities(self):
        for ability in [
            self.strength,
            self.dexterity,
            self.constitution,
            self.intelligence,
            self.wisdom,
            self.charisma,
        ]:
            ability = self.roll_dice()

    def assign_hitpoints(self):
        self.hitpoints = 10 + modifier(self.constitution)

def modifier(value):
    return max(-5, min(value - 10, 5))