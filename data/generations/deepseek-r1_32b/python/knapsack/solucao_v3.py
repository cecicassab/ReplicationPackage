def maximum_value(maximum_weight, items):
    sum_zero = 0
    non_zero_items = []
    for item in items:
        if item['weight'] == 0:
            sum_zero += item['value']
        else:
            non_zero_items.append(item)
    
    dp = [0] * (maximum_weight + 1)
    for item in non_zero_items:
        weight = item['weight']
        value = item['value']
        for w in range(maximum_weight, weight - 1, -1):
            if dp[w - weight] + value > dp[w]:
                dp[w] = dp[w - weight] + value
    
    max_val = max(dp) + sum_zero
    return max_val