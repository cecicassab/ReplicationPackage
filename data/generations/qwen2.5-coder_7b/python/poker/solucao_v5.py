from collections import Counter

def best_hands(hands):
    def hand_rank(hand):
        ranks = '23456789TJQKA'
        rank_counts = Counter(''.join(sorted(hand, key=ranks.index)))
        straight = max(ranks.index(r) - ranks.index(ranks[i-1]) for i, r in enumerate(ranks) if r in rank_counts) == 4
        flush = len(set(s for r, s in hand)) == 1
        if straight and flush:
            return 8, ranks.index(hand[-1][0])
        if 4 in rank_counts.values():
            return 7, rank_counts.most_common(1)[0][0]
        if 3 in rank_counts.values() and 2 in rank_counts.values():
            return 6, rank_counts.most_common(2)[0][0], rank_counts.most_common(2)[1][0]
        if flush:
            return 5, rank_counts.most_common(5)[::-1]
        if straight:
            return 4, ranks.index(hand[-1][0])
        if 3 in rank_counts.values():
            return 3, rank_counts.most_common(1)[0][0]
        if len([v for v in rank_counts.values() if v == 2]) == 2:
            return 2, rank_counts.most_common(2)[0][0], rank_counts.most_common(2)[1][0]
        if 2 in rank_counts.values():
            return 1, rank_counts.most_common(1)[0][0]
        return 0, rank_counts.most_common(5)[::-1]

    return max(hands, key=hand_rank)