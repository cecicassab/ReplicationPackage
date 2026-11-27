def combinations(target, size, exclude):
    from itertools import combinations as comb
    
    # Generate all possible combinations of 'size' numbers from 1 to 9
    all_combinations = comb(range(1, 10), size)
    
    # Filter combinations to include only those that sum to 'target' and do not contain any 'exclude' numbers
    valid_combinations = [c for c in all_combinations if sum(c) == target and not any(x in c for x in exclude)]
    
    # Sort the valid combinations
    valid_combinations.sort()
    
    return valid_combinations