import itertools

def combinations(target, size, exclude):
    valid = []
    for combo in itertools.combinations(range(1, 10), size):
        if sum(combo) == target and all(d not in exclude for d in combo):
            valid.append(combo)
    valid.sort()
    return valid