from itertools import combinations as comb

def combinations(target, size, exclude):
    valid_combinations = []
    digits = [i for i in range(1, 10) if i not in exclude]
    for combo in comb(digits, size):
        if sum(combo) == target:
            valid_combinations.append(combo)
    return sorted(valid_combinations)