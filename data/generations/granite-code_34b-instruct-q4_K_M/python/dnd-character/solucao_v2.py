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

    def assign_ability(self, ability):
        ability_score = self.roll()
        setattr(self, ability, ability_score)

    def assign_all_abilities(self):
        for ability in ['strength', 'dexterity', 'constitution', 'intelligence', 'wisdom', 'charisma']:
            self.assign_ability(ability)

    def calculate_hitpoints(self):
        self.hitpoints = 10 + modifier(self.constitution)


def modifier(value):
    return int((value - 10) / 2)