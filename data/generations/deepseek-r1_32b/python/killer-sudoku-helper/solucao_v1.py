import itertools

def combinations(target, size, exclude):
    exclude_set = set(exclude)
    result = []
    for combo in itertools.combinations(range(1, 10), size):
        if sum(combo) == target and all(d not in exclude_set for d in combo):
            result.append(combo)
    return result