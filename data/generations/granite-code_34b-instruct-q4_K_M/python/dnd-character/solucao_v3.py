class Character:
    def __init__(self):
        self.strength = 0
        self.dexterity = 0
        self.constitution = 0
        self.intelligence = 0
        self.wisdom = 0
        self.charisma = 0
        self.hitpoints = 0

    def roll(self):
        from random import randint
        dice = [randint(1, 6) for _ in range(4)]
        dice.sort(reverse=True)
        return sum(dice[0:3])

    def generate(self):
        for ability in [
            self.strength, self.dexterity, self.constitution,
            self.intelligence, self.wisdom, self.charisma
        ]:
            ability = self.roll()
        self.constitution = modifier(self.constitution)
        self.hitpoints = 10 + self.constitution


def modifier(value):
    return max(int((value - 10) / 2), -4)