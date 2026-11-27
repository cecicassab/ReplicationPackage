from itertools import combinations as comb

def combinations(target, size, exclude):
    digits = set(range(1, 10)) - set(exclude)
    valid_combinations = []
    
    for combo in comb(digits, size):
        if sum(combo) == target:
            valid_combinations.append(tuple(sorted(combo)))
    
    return sorted(valid_combinations)