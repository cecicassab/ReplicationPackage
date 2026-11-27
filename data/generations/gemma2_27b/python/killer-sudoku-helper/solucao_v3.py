def combinations(target, size, exclude):
    def backtrack(index, current_sum, combination):
        if index == size:
            if current_sum == target and combination not in seen:
                seen.add(tuple(combination))
                result.append(combination.copy())
            return

        for digit in range(1, 10):
            if digit not in exclude and digit not in combination:
                combination.append(digit)
                backtrack(index + 1, current_sum + digit, combination)
                combination.pop()

    result = []
    seen = set()
    backtrack(0, 0, [])
    return sorted(result)