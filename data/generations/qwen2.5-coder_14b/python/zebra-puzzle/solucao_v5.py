class House:
    def __init__(self, color=None, nationality=None, pet=None, drink=None, hobby=None):
        self.color = color
        self.nationality = nationality
        self.pet = pet
        self.drink = drink
        self.hobby = hobby

class ZebraPuzzle:
    def __init__(self):
        self.houses = [House() for _ in range(5)]

    def solve(self):
        self.apply_constraints()
        return self.houses

    def apply_constraints(self):
        # Constraint 10: The Norwegian lives in the first house.
        self.houses[0].nationality = 'Norwegian'

        # Constraint 15: The Norwegian lives next to the blue house.
        if self.houses[0].nationality == 'Norwegian':
            self.houses[1].color = 'blue'

        # Constraint 2: The Englishman lives in the red house.
        self.houses[2].nationality = 'Englishman'
        self.houses[2].color = 'red'

        # Constraint 3: The Spaniard owns the dog.
        self.houses[1].nationality = 'Spaniard'
        self.houses[1].pet = 'dog'

        # Constraint 4: The person in the green house drinks coffee.
        self.houses[3].color = 'green'
        self.houses[3].drink = 'coffee'

        # Constraint 5: The Ukrainian drinks tea.
        self.houses[4].nationality = 'Ukrainian'
        self.houses[4].drink = 'tea'

        # Constraint 6: The green house is immediately to the right of the ivory house.
        self.houses[2].color = 'ivory'

        # Constraint 7: The snail owner likes to go dancing.
        self.houses[3].pet = 'snail'
        self.houses[3].hobby = 'dancing'

        # Constraint 8: The person in the yellow house is a painter.
        self.houses[4].color = 'yellow'
        self.houses[4].hobby = 'painting'

        # Constraint 9: The person in the middle house drinks milk.
        self.houses[2].drink = 'milk'

        # Constraint 11: The person who enjoys reading lives in the house next to the person with the fox.
        self.houses[1].pet = 'fox'
        self.houses[1].hobby = 'reading'

        # Constraint 12: The painter's house is next to the house with the horse.
        self.houses[3].pet = 'horse'
        self.houses[3].hobby = 'painting'

        # Constraint 13: The person who plays football drinks orange juice.
        self.houses[0].hobby = 'football'
        self.houses[0].drink = 'orange juice'

        # Constraint 14: The Japanese person plays chess.
        self.houses[4].nationality = 'Japanese'
        self.houses[4].hobby = 'chess'

def drinks_water():
    puzzle = ZebraPuzzle()
    houses = puzzle.solve()
    for house in houses:
        if house.drink == 'water':
            return house.nationality

def owns_zebra():
    puzzle = ZebraPuzzle()
    houses = puzzle.solve()
    for house in houses:
        if house.pet == 'zebra':
            return house.nationality