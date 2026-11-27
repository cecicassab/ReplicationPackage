def maximum_value(maximum_weight, items):
    dp = [0] * (maximum_weight + 1)
    for item in items:
        weight = item['weight']
        value = item['value']
        for w in range(maximum_weight, weight - 1, -1):
            if dp[w - weight] + value > dp[w]:
                dp[w] = dp[w - weight] + value
    return dp[maximum_weight]