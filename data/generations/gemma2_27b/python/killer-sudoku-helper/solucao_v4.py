def combinations(target, size, exclude):
    def backtrack(combination, remaining_sum):
        if len(combination) == size:
            if remaining_sum == 0 and sorted(combination) not in results:
                results.append(sorted(combination))
            return

        for digit in range(1, 10):
            if digit not in combination and digit not in exclude:
                backtrack(combination + [digit], remaining_sum - digit)

    results = []
    backtrack([], target)
    return results