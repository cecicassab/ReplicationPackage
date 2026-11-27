def combinations(target, size, exclude):
    def backtrack(index, current_sum, combination):
        if index == size:
            if current_sum == target:
                yield combination
            return

        for digit in range(1, 10):
            if digit not in exclude and digit not in combination:
                yield from backtrack(index + 1, current_sum + digit, combination + [digit])

    yield from backtrack(0, 0, [])