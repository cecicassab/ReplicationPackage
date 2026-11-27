class House:
    def __init__(self, color, nationality, pet, drink, hobby):
        self.color = color
        self.nationality = nationality
        self.pet = pet
        self.drink = drink
        self.hobby = hobby

def drinks_water():
    houses = [House(None, None, None, None, None) for _ in range(5)]
    
    # Constraint 10: The Norwegian lives in the first house.
    houses[0].nationality = "Norwegian"
    
    # Constraint 15: The Norwegian lives next to the blue house.
    if houses[0].nationality == "Norwegian":
        houses[1].color = "blue"
    
    # Constraint 6: The green house is immediately to the right of the ivory house.
    for i in range(4):
        if houses[i].color == "ivory":
            houses[i+1].color = "green"
    
    # Constraint 4: The person in the green house drinks coffee.
    for house in houses:
        if house.color == "green":
            house.drink = "coffee"
    
    # Constraint 9: The person in the middle house drinks milk.
    houses[2].drink = "milk"
    
    # Constraint 2: The Englishman lives in the red house.
    for house in houses:
        if house.nationality == "Englishman":
            house.color = "red"
    
    # Constraint 3: The Spaniard owns the dog.
    for house in houses:
        if house.nationality == "Spaniard":
            house.pet = "dog"
    
    # Constraint 5: The Ukrainian drinks tea.
    for house in houses:
        if house.nationality == "Ukrainian":
            house.drink = "tea"
    
    # Constraint 7: The snail owner likes to go dancing.
    for house in houses:
        if house.pet == "snail":
            house.hobby = "dancing"
    
    # Constraint 8: The person in the yellow house is a painter.
    for house in houses:
        if house.color == "yellow":
            house.hobby = "painting"
    
    # Constraint 13: The person who plays football drinks orange juice.
    for house in houses:
        if house.hobby == "football":
            house.drink = "orange juice"
    
    # Constraint 14: The Japanese person plays chess.
    for house in houses:
        if house.nationality == "Japanese":
            house.hobby = "chess"
    
    # Constraint 11: The person who enjoys reading lives in the house next to the person with the fox.
    for i in range(4):
        if houses[i].pet == "fox":
            if houses[i+1].hobby == "reading":
                continue
            elif houses[i-1].hobby == "reading":
                continue
            else:
                raise ValueError("No valid arrangement found")
    
    # Constraint 12: The painter's house is next to the house with the horse.
    for i in range(4):
        if houses[i].hobby == "painting":
            if houses[i+1].pet == "horse":
                continue
            elif houses[i-1].pet == "horse":
                continue
            else:
                raise ValueError("No valid arrangement found")
    
    for house in houses:
        if house.drink == "water":
            return house.nationality

def owns_zebra():
    houses = [House(None, None, None, None, None) for _ in range(5)]
    
    # Constraint 10: The Norwegian lives in the first house.
    houses[0].nationality = "Norwegian"
    
    # Constraint 15: The Norwegian lives next to the blue house.
    if houses[0].nationality == "Norwegian":
        houses[1].color = "blue"
    
    # Constraint 6: The green house is immediately to the right of the ivory house.
    for i in range(4):
        if houses[i].color == "ivory":
            houses[i+1].color = "green"
    
    # Constraint 4: The person in the green house drinks coffee.
    for house in houses:
        if house.color == "green":
            house.drink = "coffee"
    
    # Constraint 9: The person in the middle house drinks milk.
    houses[2].drink = "milk"
    
    # Constraint 2: The Englishman lives in the red house.
    for house in houses:
        if house.nationality == "Englishman":
            house.color = "red"
    
    # Constraint 3: The Spaniard owns the dog.
    for house in houses:
        if house.nationality == "Spaniard":
            house.pet = "dog"
    
    # Constraint 5: The Ukrainian drinks tea.
    for house in houses:
        if house.nationality == "Ukrainian":
            house.drink = "tea"
    
    # Constraint 7: The snail owner likes to go dancing.
    for house in houses:
        if house.pet == "snail":
            house.hobby = "dancing"
    
    # Constraint 8: The person in the yellow house is a painter.
    for house in houses:
        if house.color == "yellow":
            house.hobby = "painting"
    
    # Constraint 13: The person who plays football drinks orange juice.
    for house in houses:
        if house.hobby == "football":
            house.drink = "orange juice"
    
    # Constraint 14: The Japanese person plays chess.
    for house in houses:
        if house.nationality == "Japanese":
            house.hobby = "chess"
    
    # Constraint 11: The person who enjoys reading lives in the house next to the person with the fox.
    for i in range(4):
        if houses[i].pet == "fox":
            if houses[i+1].hobby == "reading":
                continue
            elif houses[i-1].hobby == "reading":
                continue
            else:
                raise ValueError("No valid arrangement found")
    
    # Constraint 12: The painter's house is next to the house with the horse.
    for i in range(4):
        if houses[i].hobby == "painting":
            if houses[i+1].pet == "horse":
                continue
            elif houses[i-1].pet == "horse":
                continue
            else:
                raise ValueError("No valid arrangement found")
    
    for house in houses:
        if house.pet == "zebra":
            return house.nationality