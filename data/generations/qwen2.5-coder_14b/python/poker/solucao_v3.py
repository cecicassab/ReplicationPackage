from collections import Counter

class PokerHand:
    def __init__(self, hand):
        self.hand = hand
        self.ranks = sorted([self.rank_value(r) for r, s in hand], reverse=True)
        self.suits = [s for r, s in hand]
        self.rank_counts = sorted(Counter(self.ranks).values(), reverse=True)
        self.is_flush = len(set(self.suits)) == 1
        self.is_straight = len(set(self.ranks)) == 5 and (self.ranks[0] - self.ranks[4] == 4)

    def rank_value(self, rank):
        if rank == 'A':
            return 14
        elif rank == 'K':
            return 13
        elif rank == 'Q':
            return 12
        elif rank == 'J':
            return 11
        else:
            return int(rank)

    def hand_rank(self):
        if self.is_flush and self.is_straight:
            return (8, self.ranks)  # Straight Flush
        elif self.rank_counts == [4, 1]:
            return (7, self.rank_counts, self.ranks)  # Four of a Kind
        elif self.rank_counts == [3, 2]:
            return (6, self.rank_counts, self.ranks)  # Full House
        elif self.is_flush:
            return (5, self.ranks)  # Flush
        elif self.is_straight:
            return (4, self.ranks)  # Straight
        elif self.rank_counts == [3, 1, 1]:
            return (3, self.rank_counts, self.ranks)  # Three of a Kind
        elif self.rank_counts == [2, 2, 1]:
            return (2, self.rank_counts, self.ranks)  # Two Pair
        elif self.rank_counts == [2, 1, 1, 1]:
            return (1, self.rank_counts, self.ranks)  # One Pair
        else:
            return (0, self.ranks)  # High Card

def best_hands(hands):
    hand_objects = [PokerHand(hand) for hand in hands]
    best_hand = max(hand_objects, key=lambda x: x.hand_rank())
    return [hand.hand for hand in hand_objects if hand.hand_rank() == best_hand.hand_rank()]