import itertools

def combinations(target, size, exclude):
    result = []
    for combo in itertools.combinations(range(1, 10), size):
        if sum(combo) == target:
            valid = True
            for num in combo:
                if num in exclude:
                    valid = False
                    break
            if valid:
                result.append(combo)
    return result