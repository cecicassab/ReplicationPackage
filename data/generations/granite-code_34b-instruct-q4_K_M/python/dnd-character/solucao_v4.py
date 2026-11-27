class Character:
    def __init__(self):
        self.strength = 0
        self.dexterity = 0
        self.constitution = 0
        self.intelligence = 0
        self.wisdom = 0
        self.charisma = 0

    def hitpoints(self):
        return 10 + modifier(self.constitution)

def modifier(value):
    return max(-5, min(value - 10, 5))