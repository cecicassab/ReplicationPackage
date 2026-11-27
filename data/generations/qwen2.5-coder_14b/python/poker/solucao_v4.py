from collections import Counter

class PokerHand:
    def __init__(self, hand):
        self.hand = hand
        self.ranks = sorted(['--23456789TJQKA'.index(r) for r, s in hand])
        self.suits = [s for r, s in hand]
        self.rank_counts = sorted(Counter(self.ranks).values())
        self.is_flush = len(set(self.suits)) == 1
        self.is_straight = len(set(self.ranks)) == 5 and (self.ranks[4] - self.ranks[0] == 4 or self.ranks == [2, 3, 4, 5, 14])

    def hand_rank(self):
        if self.is_flush and self.is_straight:
            return (8, self.ranks[4])
        elif self.rank_counts == [1, 1, 1, 2]:
            return (6, self.rank_counts[3], self.rank_counts[0])
        elif self.rank_counts == [1, 2, 2]:
            return (5, self.rank_counts[2], self.rank_counts[1])
        elif self.is_flush:
            return (5, *self.ranks[::-1])
        elif self.is_straight:
            return (4, self.ranks[4])
        elif self.rank_counts == [1, 1, 3]:
            return (3, self.rank_counts[2], *self.ranks[::-1])
        elif self.rank_counts == [2, 2, 1]:
            return (2, self.rank_counts[1], self.rank_counts[0], *self.ranks[::-1])
        elif self.rank_counts == [1, 4]:
            return (1, self.rank_counts[1], *self.ranks[::-1])
        else:
            return (0, *self.ranks[::-1])

def best_hands(hands):
    return max(hands, key=lambda h: PokerHand(h).hand_rank()).hand