from itertools import combinations as comb

def combinations(target, size, exclude):
    digits = [i for i in range(1, 10) if i not in exclude]
    valid_combinations = [combo for combo in comb(digits, size) if sum(combo) == target]
    return sorted(valid_combinations)