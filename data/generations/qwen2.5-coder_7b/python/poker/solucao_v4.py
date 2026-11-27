from collections import Counter

def best_hands(hands):
    def hand_rank(hand):
        ranks = '23456789TJQKA'
        rank_counts = Counter(''.join(sorted(hand, key=ranks.index)))
        straight = max(ranks.index(r) - ranks.index(ranks[i-1]) for i, r in enumerate(ranks) if r in rank_counts) == 4
        flush = len(set(s for r, s in hand)) == 1
        if straight and flush:
            return (8, ranks.index(hand[-1][0]))
        if 4 in rank_counts.values():
            return (7, ranks.index(next(r for r, c in rank_counts.items() if c == 4)))
        if 3 in rank_counts.values() and 2 in rank_counts.values():
            return (6, ranks.index(next(r for r, c in rank_counts.items() if c == 3)), ranks.index(next(r for r, c in rank_counts.items() if c == 2)))
        if flush:
            return (5, tuple(ranks.index(r) for r, s in sorted(hand, key=ranks.index)))
        if straight:
            return (4, ranks.index(hand[-1][0]))
        if 3 in rank_counts.values():
            return (3, ranks.index(next(r for r, c in rank_counts.items() if c == 3)), tuple(ranks.index(r) for r, c in rank_counts.items() if c == 1))
        if len([c for c in rank_counts.values() if c == 2]) == 2:
            return (2, tuple(ranks.index(r) for r, c in rank_counts.items() if c == 2), tuple(ranks.index(r) for r, c in rank_counts.items() if c == 1))
        if 2 in rank_counts.values():
            return (1, ranks.index(next(r for r, c in rank_counts.items() if c == 2)), tuple(ranks.index(r) for r, c in rank_counts.items() if c == 1))
        return (0, tuple(ranks.index(r) for r, s in sorted(hand, key=ranks.index)))

    return max(hands, key=hand_rank)