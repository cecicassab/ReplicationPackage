from collections import Counter

def best_hands(hands):
    def hand_rank(hand):
        ranks = '--23456789TJQKA'
        rank_counts = Counter(ranks.index(r) for r, s in hand)
        rank_counts = sorted(rank_counts.items(), reverse=True)
        if len(rank_counts) == 5 and rank_counts[0][1] == 1:
            straight = rank_counts[0][0] - rank_counts[-1][0] == 4
            flush = len(set(s for r, s in hand)) == 1
            if straight and flush:
                return (8, rank_counts[0][0])
            elif straight:
                return (4, rank_counts[0][0])
            elif flush:
                return (5, rank_counts[0][0])
        return (rank_counts[0][1], rank_counts)

    return max(hands, key=hand_rank)