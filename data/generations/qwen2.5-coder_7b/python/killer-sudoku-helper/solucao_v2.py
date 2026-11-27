def combinations(target, size, exclude):
    def backtrack(start, path, current_sum):
        if len(path) == size and current_sum == target:
            result.append(path[:])
            return
        if len(path) == size or current_sum > target:
            return
        for i in range(start, 10):
            if i not in exclude and i not in path:
                path.append(i)
                backtrack(i + 1, path, current_sum + i)
                path.pop()

    result = []
    backtrack(1, [], 0)
    return sorted(result)