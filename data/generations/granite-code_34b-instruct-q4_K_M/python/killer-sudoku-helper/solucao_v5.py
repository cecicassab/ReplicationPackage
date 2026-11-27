def combinations(target, size, exclude):
    """
    Return all possible combinations of digits that add up to the target sum.
    The combinations must be sorted and exclude any digits in the exclude list.
    """
    def _combinations(target, size, exclude, current=[]):
        if target < 0 or size < 0:
            return []
        if target == 0 and size == 0:
            return [current]
        if target == 0 or size == 0:
            return []

        return [
            combination
            for digit in range(1, 10)
            if digit not in exclude
            for combination in _combinations(target - digit, size - 1, exclude, current + [digit])
        ]

    return sorted(set(map(lambda x: "".join(map(str, x)), _combinations(target, size, exclude))))