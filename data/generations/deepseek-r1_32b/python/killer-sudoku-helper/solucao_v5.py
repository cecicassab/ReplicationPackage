import itertools

def combinations(target, size, exclude):
    possible = [d for d in range(1, 10) if d not in exclude]
    if len(possible) < size:
        return []
    all_combinations = itertools.combinations(possible, size)
    valid = []
    for comb in all_combinations:
        if sum(comb) == target:
            valid.append(comb)
    return valid