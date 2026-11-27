def maximum_value(maximum_weight, items):
    class Item:
        def __init__(self, weight, value):
            self.weight = weight
            self.value = value
            self.ratio = value / weight

    items.sort(key=lambda x: x['ratio'], reverse=True)
    total_value = 0
    remaining_weight = maximum_weight

    for item in items:
        if item['weight'] <= remaining_weight:
            total_value += item['value']
            remaining_weight -= item['weight']
        else:
            total_value += (item['value'] / item['weight']) * remaining_weight
            break

    return int(total_value)