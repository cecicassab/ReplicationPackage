def combinations(target, size, exclude):
    """
    Generate all possible combinations of digits that add up to the target sum,
    given the size of the combinations and a set of digits to exclude.
    """
    if size == 1:
        return [[digit] for digit in range(1, target + 1) if digit not in exclude]
    else:
        return [
            [digit] + combination
            for digit in range(1, target + 1)
            if digit not in exclude
            for combination in combinations(target - digit, size - 1, exclude)
        ]