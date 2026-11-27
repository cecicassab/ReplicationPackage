def maximum_value(maximum_weight, items):
    """
    Returns the maximum value that can be obtained by selecting items
    from the given list, given a maximum weight.
    """
    n = len(items)
    dp = [[0 for _ in range(maximum_weight + 1)] for _ in range(n + 1)]

    for i in range(1, n + 1):
        for w in range(1, maximum_weight + 1):
            item_weight = items[i - 1]["weight"]
            item_value = items[i - 1]["value"]

            if item_weight > w:
                dp[i][w] = dp[i - 1][w]
            else:
                dp[i][w] = max(
                    dp[i - 1][w],
                    dp[i - 1][w - item_weight] + item_value
                )

    return dp[n][maximum_weight]