from itertools import combinations as comb

def combinations(target, size, exclude):
    digits = set(range(1, 10)) - set(exclude)
    valid_combinations = [c for c in comb(digits, size) if sum(c) == target]
    return sorted(valid_combinations)