def maximum_value(maximum_weight, items):
    """
    Returns the maximum value that can be obtained by selecting items
    from the given list, while respecting the given maximum weight.
    """
    if not items:
        return 0

    if len(items) == 1:
        if items[0]['weight'] <= maximum_weight:
            return items[0]['value']
        else:
            return 0

    if items[0]['weight'] <= maximum_weight:
        without = maximum_value(maximum_weight, items[1:])
        with_ = items[0]['value'] + maximum_value(maximum_weight - items[0]['weight'], items[1:])
        return max(without, with_)
    else:
        return maximum_value(maximum_weight, items[1:])