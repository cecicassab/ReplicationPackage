def combinations(target, size, exclude):
    if size == 1:
        return [[target]]
    if target < 1 or size > target:
        return []
    if exclude and target in exclude:
        return []
    result = []
    for i in range(1, target + 1):
        if exclude and i in exclude:
            continue
        rest = combinations(target - i, size - 1, exclude)
        for r in rest:
            result.append([i] + r)
    return result