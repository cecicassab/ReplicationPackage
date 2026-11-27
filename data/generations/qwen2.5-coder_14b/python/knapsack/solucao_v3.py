class KnapsackSolver:
    def __init__(self, maximum_weight, items):
        self.maximum_weight = maximum_weight
        self.items = items
        self.memo = {}

    def solve(self):
        return self._knapsack(len(self.items) - 1, self.maximum_weight)

    def _knapsack(self, index, weight):
        if index < 0 or weight == 0:
            return 0
        if (index, weight) in self.memo:
            return self.memo[(index, weight)]

        item = self.items[index]
        if item["weight"] > weight:
            result = self._knapsack(index - 1, weight)
        else:
            result = max(
                self._knapsack(index - 1, weight),
                item["value"] + self._knapsack(index - 1, weight - item["weight"])
            )

        self.memo[(index, weight)] = result
        return result

def maximum_value(maximum_weight, items):
    solver = KnapsackSolver(maximum_weight, items)
    return solver.solve()