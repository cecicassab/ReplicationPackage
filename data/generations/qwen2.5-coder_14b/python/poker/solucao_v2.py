from collections import Counter

def best_hands(hands):
    def hand_rank(hand):
        ranks = '--23456789TJQKA'
        rank_counts = Counter(ranks.index(r) for r, s in hand)
        rank_counts = sorted(rank_counts.items(), reverse=True)
        counts, ranks = zip(*rank_counts)
        if len(counts) == 5 and ranks[0] - ranks[4] == 4:
            straight = True
        else:
            straight = False
        flush = len(set(s for r, s in hand)) == 1
        if straight and flush:
            return (8, ranks)
        elif counts == (4, 1):
            return (7, ranks)
        elif counts == (3, 2):
            return (6, ranks)
        elif flush:
            return (5, ranks)
        elif straight:
            return (4, ranks)
        elif counts == (3, 1, 1):
            return (3, ranks)
        elif counts == (2, 2, 1):
            return (2, ranks)
        elif counts == (2, 1, 1, 1):
            return (1, ranks)
        else:
            return (0, ranks)

    return max(hands, key=hand_rank)