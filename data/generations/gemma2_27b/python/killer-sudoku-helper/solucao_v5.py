def combinations(target, size, exclude):
    def is_valid(combination):
        return sum(combination) == target and len(set(combination)) == size and all(digit not in exclude for digit in combination)

    result = []
    for combination in itertools.permutations(range(1, 10), size):
        if is_valid(combination):
            result.append(combination)
    return sorted([list(combination) for combination in set(result)])