def combinations(target, size, exclude):
    """
    Calculate all possible combinations of size `size` that add up to `target`,
    excluding any digits in the `exclude` set.
    """
    if size == 1:
        return [[target]]

    result = []
    for i in range(1, target + 1):
        if i in exclude:
            continue

        exclude.add(i)
        for comb in combinations(target - i, size - 1, exclude):
            result.append([i] + comb)
        exclude.remove(i)

    return result