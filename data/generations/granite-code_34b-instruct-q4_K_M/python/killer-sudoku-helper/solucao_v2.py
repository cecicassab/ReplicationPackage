def combinations(target, size, exclude):
    def _combinations(target, size, exclude, current, result):
        if size == 0:
            result.append(current)
            return

        for i in range(1, target + 1):
            if i in exclude:
                continue

            _combinations(target - i, size - 1, exclude, current + [i], result)

    result = []
    _combinations(target, size, exclude, [], result)
    return sorted(result)