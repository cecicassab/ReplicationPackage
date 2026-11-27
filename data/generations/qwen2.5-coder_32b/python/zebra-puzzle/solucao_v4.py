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
            if nationality_perm[0] != 'Norwegian' or abs(nationality_perm.index('Norwegian') - color_perm.index('blue')) != 1:
                continue
            for pet_perm in permutations(pets):
                if nationality_perm[nationalities.index('Spaniard')] != pet_perm[pets.index('dog')]:
                    continue
                for drink_perm in permutations(drinks):
                    if drink_perm[2] != 'milk' or nationality_perm[nationalities.index('Ukrainian')] != drink_perm[drinks.index('tea')] or color_perm[colors.index('green')] != drink_perm[drinks.index('coffee')]:
                        continue
                    for hobby_perm in permutations(hobbies):
                        if nationality_perm[nationalities.index('Englishman')] != color_perm[colors.index('red')] or hobby_perm[hobbies.index('painter')] != color_perm[colors.index('yellow')] or hobby_perm[hobbies.index('dancing')] != pet_perm[pets.index('snails')] or hobby_perm[hobbies.index('football')] != drink_perm[drinks.index('orange juice')] or nationality_perm[nationalities.index('Japanese')] != hobby_perm[hobbies.index('chess')]:
                            continue
                        if abs(pet_perm.index('fox') - hobby_perm.index('reading')) != 1 or abs(pet_perm.index('horse') - hobby_perm.index('painter')) != 1:
                            continue
                        water_drinker = nationality_perm[drink_perm.index('water')]
                        zebra_owner = nationality_perm[pet_perm.index('zebra')]
                        break
                    else:
                        continue
                    break
                else:
                    continue
                break
            else:
                continue
            break
        else:
            continue
        break

    return water_drinker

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
            if nationality_perm[0] != 'Norwegian' or abs(nationality_perm.index('Norwegian') - color_perm.index('blue')) != 1:
                continue
            for pet_perm in permutations(pets):
                if nationality_perm[nationalities.index('Spaniard')] != pet_perm[pets.index('dog')]:
                    continue
                for drink_perm in permutations(drinks):
                    if drink_perm[2] != 'milk' or nationality_perm[nationalities.index('Ukrainian')] != drink_perm[drinks.index('tea')] or color_perm[colors.index('green')] != drink_perm[drinks.index('coffee')]:
                        continue
                    for hobby_perm in permutations(hobbies):
                        if nationality_perm[nationalities.index('Englishman')] != color_perm[colors.index('red')] or hobby_perm[hobbies.index('painter')] != color_perm[colors.index('yellow')] or hobby_perm[hobbies.index('dancing')] != pet_perm[pets.index('snails')] or hobby_perm[hobbies.index('football')] != drink_perm[drinks.index('orange juice')] or nationality_perm[nationalities.index('Japanese')] != hobby_perm[hobbies.index('chess')]:
                            continue
                        if abs(pet_perm.index('fox') - hobby_perm.index('reading')) != 1 or abs(pet_perm.index('horse') - hobby_perm.index('painter')) != 1:
                            continue
                        water_drinker = nationality_perm[drink_perm.index('water')]
                        zebra_owner = nationality_perm[pet_perm.index('zebra')]
                        break
                    else:
                        continue
                    break
                else:
                    continue
                break
            else:
                continue
            break
        else:
            continue
        break

    return zebra_owner