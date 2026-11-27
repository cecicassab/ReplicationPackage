def combinations(target, size, exclude):
    from itertools import combinations as comb
    
    def is_valid_combination(c):
        return all(num not in exclude for num in c)
    
    all_numbers = set(range(1, 10)) - set(exclude)
    valid_combinations = [c for c in comb(all_numbers, size) if sum(c) == target and is_valid_combination(c)]
    return sorted(valid_combinations)