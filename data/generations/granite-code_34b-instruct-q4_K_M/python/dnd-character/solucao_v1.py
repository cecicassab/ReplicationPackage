class Character:
    def __init__(self):
        self.strength = 0
        self.dexterity = 0
        self.constitution = 0
        self.intelligence = 0
        self.wisdom = 0
        self.charisma = 0
        self.hitpoints = 0

    def generate(self):
        from random import randint
        dice = [randint(1, 6) for _ in range(4)]
        dice.sort(reverse=True)
        for i in range(6):
            ability = getattr(self, Ability[i])
            setattr(self, Ability[i], sum(dice))
            dice = [randint(1, 6) for _ in range(4)]
            dice.sort(reverse=True)
        self.constitution = max(3, self.constitution)
        self.hitpoints = 10 + modifier(self.constitution)

def modifier(value):
    return max(-4, min((value - 10) // 2, 4))