from collections import Counter

def best_hands(hands):
    def evaluate_hand(hand):
        ranks = '23456789TJQKA'
        rank_counts = Counter(''.join(sorted(hand, key=lambda x: ranks.index(x))))
        straight = max([ranks.index(x) - ranks.index(y) for x, y in zip(hand, hand[1:])]) == 4
        flush = len(set(card[1] for card in hand)) == 1
        if straight and flush:
            return 8, ranks.index(hand[-1])
        if rank_counts.most_common(1)[0][1] == 4:
            return 7, ranks.index(rank_counts.most_common(1)[0][0])
        if rank_counts.most_common(1)[0][1] == 3 and rank_counts.most_common(2)[1][1] == 2:
            return 6, ranks.index(rank_counts.most_common(1)[0][0]), ranks.index(rank_counts.most_common(2)[1][0])
        if flush:
            return 5, [ranks.index(card[0]) for card in hand]
        if straight:
            return 4, ranks.index(hand[-1])
        if rank_counts.most_common(1)[0][1] == 3:
            return 3, ranks.index(rank_counts.most_common(1)[0][0]), [ranks.index(card[0]) for card in hand if card[0] != rank_counts.most_common(1)[0][0]]
        if rank_counts.most_common(2)[0][1] == 2 and rank_counts.most_common(2)[1][1] == 2:
            return 2, [ranks.index(card[0]) for card in hand if rank_counts.most_common(2)[0][0] == card[0] or rank_counts.most_common(2)[1][0] == card[0]]
        if rank_counts.most_common(1)[0][1] == 2:
            return 1, ranks.index(rank_counts.most_common(1)[0][0]), [ranks.index(card[0]) for card in hand if card[0] != rank_counts.most_common(1)[0][0]]
        return 0, [ranks.index(card[0]) for card in hand]

    return max(hands, key=evaluate_hand)