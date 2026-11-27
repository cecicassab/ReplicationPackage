import itertools

def combinations(target, size, exclude):
    available = [d for d in range(1, 10) if d not in exclude]
    all_combinations = itertools.combinations(available, size)
    valid = [comb for comb in all_combinations if sum(comb) == target]
    return valid