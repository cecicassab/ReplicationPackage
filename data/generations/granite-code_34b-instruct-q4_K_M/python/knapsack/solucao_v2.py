def maximum_value(maximum_weight, items):
    n = len(items)
    dp = [[0 for _ in range(maximum_weight + 1)] for _ in range(n + 1)]
    for i in range(1, n + 1):
        item_weight = items[i - 1]["weight"]
        item_value = items[i - 1]["value"]
        for j in range(1, maximum_weight + 1):
            if item_weight > j:
                dp[i][j] = dp[i - 1][j]
            else:
                dp[i][j] = max(dp[i - 1][j], dp[i - 1][j - item_weight] + item_value)
    return dp[n][maximum_weight]