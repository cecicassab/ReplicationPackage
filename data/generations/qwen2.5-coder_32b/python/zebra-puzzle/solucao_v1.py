from itertools import permutations

def drinks_water():
    houses = [1, 2, 3, 4, 5]
    colors = ['red', 'green', 'ivory', 'yellow', 'blue']
    nationalities = ['Englishman', 'Spaniard', 'Ukrainian', 'Norwegian', 'Japanese']
    pets = ['dog', 'snails', 'fox', 'horse', 'zebra']
    drinks = ['coffee', 'tea', 'milk', 'orange juice', 'water']
    hobbies = ['dancing', 'painter', 'reading', 'football', 'chess']

    for color_perm in permutations(colors):
        if color_perm[colors.index('green')] != color_perm[colors.index('ivory')] + 1:
            continue
        for nationality_perm in permutations(nationalities):
            if nationality_perm[0] != 'Norwegian':
                continue
            if abs(nationality_perm.index('Norwegian') - color_perm.index('blue')) != 1:
                continue
            if nationality_perm[color_perm.index('red')] != 'Englishman':
                continue
            if nationality_perm[color_perm.index('green')] != 'Spaniard':
                continue
            for pet_perm in permutations(pets):
                if nationality_perm[color_perm.index('green')] != pet_perm.index('dog') + 1:
                    continue
                for drink_perm in permutations(drinks):
                    if color_perm.index('green') != drink_perm.index('coffee') + 1:
                        continue
                    if nationality_perm.index('Ukrainian') != drink_perm.index('tea') + 1:
                        continue
                    if drink_perm[2] != 'milk':
                        continue
                    for hobby_perm in permutations(hobbies):
                        if nationality_perm[color_perm.index('yellow')] != hobby_perm.index('painter') + 1:
                            continue
                        if hobby_perm.index('dancing') != pet_perm.index('snails') + 1:
                            continue
                        if abs(hobby_perm.index('reading') - pet_perm.index('fox')) != 1:
                            continue
                        if abs(hobby_perm.index('painter') - pet_perm.index('horse')) != 1:
                            continue
                        if hobby_perm.index('football') != drink_perm.index('orange juice') + 1:
                            continue
                        if nationality_perm.index('Japanese') != hobby_perm.index('chess') + 1:
                            continue
                        if nationality_perm[drink_perm.index('water')] == 'Norwegian':
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == 'Norwegian':
                            continue
                        if nationality_perm[drink_perm.index('water')] == 'Englishman':
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == 'Englishman':
                            continue
                        if nationality_perm[drink_perm.index('water')] == 'Spaniard':
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == 'Spaniard':
                            continue
                        if nationality_perm[drink_perm.index('water')] == 'Japanese':
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == 'Japanese':
                            continue
                        if nationality_perm[drink_perm.index('water')] == nationality_perm[color_perm.index('red')]:
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == nationality_perm[color_perm.index('red')]:
                            continue
                        if nationality_perm[drink_perm.index('water')] == nationality_perm[color_perm.index('green')]:
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == nationality_perm[color_perm.index('green')]:
                            continue
                        if nationality_perm[drink_perm.index('water')] == nationality_perm[color_perm.index('ivory')]:
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == nationality_perm[color_perm.index('ivory')]:
                            continue
                        if nationality_perm[drink_perm.index('water')] == nationality_perm[color_perm.index('yellow')]:
                            return nationality_perm[drink_perm.index('water')]
                        if nationality_perm[pet_perm.index('zebra')] == nationality_perm[color_perm.index('yellow')]:
                            continue

def owns_zebra():
    houses = [1, 2, 3, 4, 5]
    colors = ['red', 'green', 'ivory', 'yellow', 'blue']
    nationalities = ['Englishman', 'Spaniard', 'Ukrainian', 'Norwegian', 'Japanese']
    pets = ['dog', 'snails', 'fox', 'horse', 'zebra']
    drinks = ['coffee', 'tea', 'milk', 'orange juice', 'water']
    hobbies = ['dancing', 'painter', 'reading', 'football', 'chess']

    for color_perm in permutations(colors):
        if color_perm[colors.index('green')] != color_perm[colors.index('ivory')] + 1:
            continue
        for nationality_perm in permutations(nationalities):
            if nationality_perm[0] != 'Norwegian':
                continue
            if abs(nationality_perm.index('Norwegian') - color_perm.index('blue')) != 1:
                continue
            if nationality_perm[color_perm.index('red')] != 'Englishman':
                continue
            if nationality_perm[color_perm.index('green')] != 'Spaniard':
                continue
            for pet_perm in permutations(pets):
                if nationality_perm[color_perm.index('green')] != pet_perm.index('dog') + 1:
                    continue
                for drink_perm in permutations(drinks):
                    if color_perm.index('green') != drink_perm.index('coffee') + 1:
                        continue
                    if nationality_perm.index('Ukrainian') != drink_perm.index('tea') + 1:
                        continue
                    if drink_perm[2] != 'milk':
                        continue
                    for hobby_perm in permutations(hobbies):
                        if nationality_perm[color_perm.index('yellow')] != hobby_perm.index('painter') + 1:
                            continue
                        if hobby_perm.index('dancing') != pet_perm.index('snails') + 1:
                            continue
                        if abs(hobby_perm.index('reading') - pet_perm.index('fox')) != 1:
                            continue
                        if abs(hobby_perm.index('painter') - pet_perm.index('horse')) != 1:
                            continue
                        if hobby_perm.index('football') != drink_perm.index('orange juice') + 1:
                            continue
                        if nationality_perm.index('Japanese') != hobby_perm.index('chess') + 1:
                            continue
                        if nationality_perm[drink_perm.index('water')] == 'Norwegian':
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == 'Norwegian':
                            continue
                        if nationality_perm[drink_perm.index('water')] == 'Englishman':
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == 'Englishman':
                            continue
                        if nationality_perm[drink_perm.index('water')] == 'Spaniard':
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == 'Spaniard':
                            continue
                        if nationality_perm[drink_perm.index('water')] == 'Japanese':
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == 'Japanese':
                            continue
                        if nationality_perm[drink_perm.index('water')] == nationality_perm[color_perm.index('red')]:
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == nationality_perm[color_perm.index('red')]:
                            continue
                        if nationality_perm[drink_perm.index('water')] == nationality_perm[color_perm.index('green')]:
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == nationality_perm[color_perm.index('green')]:
                            continue
                        if nationality_perm[drink_perm.index('water')] == nationality_perm[color_perm.index('ivory')]:
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == nationality_perm[color_perm.index('ivory')]:
                            continue
                        if nationality_perm[drink_perm.index('water')] == nationality_perm[color_perm.index('yellow')]:
                            continue
                        if nationality_perm[pet_perm.index('zebra')] == nationality_perm[color_perm.index('yellow')]:
                            return nationality_perm[pet_perm.index('zebra')]