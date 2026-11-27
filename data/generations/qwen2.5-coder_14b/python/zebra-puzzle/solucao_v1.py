class House:
    def __init__(self, color=None, nationality=None, pet=None, drink=None, hobby=None):
        self.color = color
        self.nationality = nationality
        self.pet = pet
        self.drink = drink
        self.hobby = hobby

class PuzzleSolver:
    def __init__(self):
        self.houses = [House() for _ in range(5)]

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

        # Constraint 6: The green house is immediately to the right of the ivory house.
        for i in range(4):
            if self.houses[i].color == 'ivory':
                self.houses[i + 1].color = 'green'

        # Constraint 9: The person in the middle house drinks milk.
        self.houses[2].drink = 'milk'

        # Constraint 1: There are five houses.
        # Constraint 2: The Englishman lives in the red house.
        # Constraint 3: The Spaniard owns the dog.
        # Constraint 4: The person in the green house drinks coffee.
        # Constraint 5: The Ukrainian drinks tea.
        # Constraint 7: The snail owner likes to go dancing.
        # Constraint 8: The person in the yellow house is a painter.
        # Constraint 11: The person who enjoys reading lives in the house next to the person with the fox.
        # Constraint 12: The painter's house is next to the house with the horse.
        # Constraint 13: The person who plays football drinks orange juice.
        # Constraint 14: The Japanese person plays chess.

    def find_solution(self):
        # Implement the logic to find the solution based on the constraints
        pass

def drinks_water():
    solver = PuzzleSolver()
    solver.solve()
    for house in solver.houses:
        if house.drink == 'water':
            return house.nationality

def owns_zebra():
    solver = PuzzleSolver()
    solver.solve()
    for house in solver.houses:
        if house.pet == 'zebra':
            return house.nationality