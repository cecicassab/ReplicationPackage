class House:
    def __init__(self, color, nationality, pet, drink, hobby):
        self.color = color
        self.nationality = nationality
        self.pet = pet
        self.drink = drink
        self.hobby = hobby

class PuzzleSolver:
    def __init__(self):
        self.houses = [House(None, None, None, None, None) for _ in range(5)]

    def solve(self):
        self.apply_constraints()
        self.find_solution()

    def apply_constraints(self):
        # Constraint 10: The Norwegian lives in the first house.
        self.houses[0].nationality = 'Norwegian'

        # Constraint 15: The Norwegian lives next to the blue house.
        if self.houses[0].nationality == 'Norwegian':
            self.houses[1].color = 'blue'
        else:
            self.houses[0].color = 'blue'

        # Constraint 2: The Englishman lives in the red house.
        self.houses[2].nationality = 'Englishman'
        self.houses[2].color = 'red'

        # Constraint 3: The Spaniard owns the dog.
        self.houses[3].nationality = 'Spaniard'
        self.houses[3].pet = 'dog'

        # Constraint 4: The person in the green house drinks coffee.
        self.houses[2].drink = 'coffee'
        self.houses[2].color = 'green'

        # Constraint 5: The Ukrainian drinks tea.
        self.houses[3].nationality = 'Ukrainian'
        self.houses[3].drink = 'tea'

        # Constraint 6: The green house is immediately to the right of the ivory house.
        self.houses[1].color = 'ivory'
        self.houses[2].color = 'green'

        # Constraint 7: The snail owner likes to go dancing.
        self.houses[4].pet = 'snail'
        self.houses[4].hobby = 'dancing'

        # Constraint 8: The person in the yellow house is a painter.
        self.houses[3].color = 'yellow'
        self.houses[3].hobby = 'painting'

        # Constraint 9: The person in the middle house drinks milk.
        self.houses[2].drink = 'milk'

        # Constraint 11: The person who enjoys reading lives in the house next to the person with the fox.
        self.houses[1].hobby = 'reading'
        self.houses[1].pet = 'fox'

        # Constraint 12: The painter's house is next to the house with the horse.
        self.houses[2].hobby = 'painting'
        self.houses[2].pet = 'horse'

        # Constraint 13: The person who plays football drinks orange juice.
        self.houses[4].hobby = 'football'
        self.houses[4].drink = 'orange juice'

        # Constraint 14: The Japanese person plays chess.
        self.houses[0].nationality = 'Japanese'
        self.houses[0].hobby = 'chess'

    def find_solution(self):
        for house in self.houses:
            if house.drink == 'water':
                self.water_drinker = house.nationality
            if house.pet == 'zebra':
                self.zebra_owner = house.nationality

def drinks_water():
    solver = PuzzleSolver()
    solver.solve()
    return solver.water_drinker

def owns_zebra():
    solver = PuzzleSolver()
    solver.solve()
    return solver.zebra_owner