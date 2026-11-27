from collections import Counter
from typing import List, Tuple

def best_hands(hands: List[str]) -> List[str]:
    def hand_rank(hand: str) -> Tuple[int, List[int]]:
        ranks = '23456789TJQKA'
        rank_counts = Counter(hand[0] for hand in hands)
        straight = max(max(ranks.index(hand[0]) for hand in hands) - min(ranks.index(hand[0]) for hand in hands) == 4, ranks.index('5') == 0 and ranks.index('A') == len(hands) - 1)
        flush = len(set(hand[1] for hand in hands)) == 1
        rank_values = [ranks.index(hand[0]) for hand in hands]
        rank_values.sort(reverse=True)
        if straight and flush:
            return (8, rank_values)
        if rank_counts.most_common(1)[0][1] == 4:
            return (7, rank_values)
        if rank_counts.most_common(1)[0][1] == 3 and len(rank_counts.most_common()) == 2:
            return (6, rank_values)
        if len(rank_counts.most_common()) == 3 and rank_counts.most_common(1)[0][1] == 2:
            return (5, rank_values)
        if len(rank_counts.most_common()) == 3 and rank_counts.most_common(1)[0][1] == 1:
            return (4, rank_values)
        if straight:
            return (3, rank_values)
        if flush:
            return (2, rank_values)
        if rank_counts.most_common(1)[0][1] == 2:
            return (1, rank_values)
        return (0, rank_values)

    return [hand for hand in hands if hand_rank(hand) == max(hand_rank(hand) for hand in hands)]