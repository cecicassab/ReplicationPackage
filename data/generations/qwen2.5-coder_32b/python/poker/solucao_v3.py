from collections import Counter

class PokerHand:
    RANKS = '23456789TJQKA'
    HAND_RANKS = {
        'high_card': 1,
        'one_pair': 2,
        'two_pair': 3,
        'three_of_a_kind': 4,
        'straight': 5,
        'flush': 6,
        'full_house': 7,
        'four_of_a_kind': 8,
        'straight_flush': 9,
        'royal_flush': 10
    }

    def __init__(self, hand):
        self.hand = hand
        self.ranks, self.suits = self._parse_hand(hand)
        self.rank_value = self._evaluate_hand()

    def _parse_hand(self, hand):
        ranks = []
        suits = []
        for card in hand.split():
            ranks.append(card[0])
            suits.append(card[1])
        return ranks, suits

    def _evaluate_hand(self):
        rank_counts = Counter(self.ranks)
        rank_values = [self.RANKS.index(r) for r in self.ranks]
        sorted_ranks = sorted(rank_values, reverse=True)
        is_flush = len(set(self.suits)) == 1
        is_straight = len(set(sorted_ranks)) == 5 and sorted_ranks[0] - sorted_ranks[-1] == 4

        if is_flush and is_straight:
            if sorted_ranks[0] == self.RANKS.index('A'):
                return (self.HAND_RANKS['royal_flush'], sorted_ranks)
            return (self.HAND_RANKS['straight_flush'], sorted_ranks)
        if is_flush:
            return (self.HAND_RANKS['flush'], sorted_ranks)
        if is_straight:
            return (self.HAND_RANKS['straight'], sorted_ranks)

        counts = sorted(rank_counts.values(), reverse=True)
        if counts == [4, 1]:
            return (self.HAND_RANKS['four_of_a_kind'], sorted_ranks)
        if counts == [3, 2]:
            return (self.HAND_RANKS['full_house'], sorted_ranks)
        if counts == [3, 1, 1]:
            return (self.HAND_RANKS['three_of_a_kind'], sorted_ranks)
        if counts == [2, 2, 1]:
            return (self.HAND_RANKS['two_pair'], sorted_ranks)
        if counts == [2, 1, 1, 1]:
            return (self.HAND_RANKS['one_pair'], sorted_ranks)
        return (self.HAND_RANKS['high_card'], sorted_ranks)

    def __lt__(self, other):
        return self.rank_value < other.rank_value

    def __eq__(self, other):
        return self.rank_value == other.rank_value

def best_hands(hands):
    poker_hands = [PokerHand(hand) for hand in hands]
    best_hand = max(poker_hands)
    return [hand.hand for hand in poker_hands if hand == best_hand]