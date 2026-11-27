from collections import Counter

class PokerHand:
    RANKS = '23456789TJQKA'
    VALUES = {rank: index for index, rank in enumerate(RANKS, start=2)}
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
        self.rank_counts = Counter(self.ranks)
        self.rank_values = sorted((self.VALUES[rank] for rank in self.ranks), reverse=True)
        self.hand_rank = self._determine_hand_rank()

    def _parse_hand(self, hand):
        ranks = []
        suits = []
        for card in hand.split():
            rank, suit = card[0], card[1]
            ranks.append(rank)
            suits.append(suit)
        return ranks, suits

    def _determine_hand_rank(self):
        if self._is_royal_flush():
            return self.HAND_RANKS['royal_flush']
        if self._is_straight_flush():
            return self.HAND_RANKS['straight_flush']
        if self._is_four_of_a_kind():
            return self.HAND_RANKS['four_of_a_kind']
        if self._is_full_house():
            return self.HAND_RANKS['full_house']
        if self._is_flush():
            return self.HAND_RANKS['flush']
        if self._is_straight():
            return self.HAND_RANKS['straight']
        if self._is_three_of_a_kind():
            return self.HAND_RANKS['three_of_a_kind']
        if self._is_two_pair():
            return self.HAND_RANKS['two_pair']
        if self._is_one_pair():
            return self.HAND_RANKS['one_pair']
        return self.HAND_RANKS['high_card']

    def _is_royal_flush(self):
        return self._is_straight_flush() and self.rank_values == [14, 13, 12, 11, 10]

    def _is_straight_flush(self):
        return self._is_flush() and self._is_straight()

    def _is_four_of_a_kind(self):
        return any(count == 4 for count in self.rank_counts.values())

    def _is_full_house(self):
        return sorted(self.rank_counts.values()) == [2, 3]

    def _is_flush(self):
        return len(set(self.suits)) == 1

    def _is_straight(self):
        return len(set(self.rank_values)) == 5 and self.rank_values[0] - self.rank_values[-1] == 4

    def _is_three_of_a_kind(self):
        return any(count == 3 for count in self.rank_counts.values())

    def _is_two_pair(self):
        return sorted(self.rank_counts.values()) == [1, 2, 2]

    def _is_one_pair(self):
        return any(count == 2 for count in self.rank_counts.values())

    def __gt__(self, other):
        if self.hand_rank != other.hand_rank:
            return self.hand_rank > other.hand_rank
        for self_val, other_val in zip(self.rank_values, other.rank_values):
            if self_val != other_val:
                return self_val > other_val
        return False

    def __eq__(self, other):
        return self.hand_rank == other.hand_rank and self.rank_values == other.rank_values

def best_hands(hands):
    poker_hands = [PokerHand(hand) for hand in hands]
    best_hand = max(poker_hands)
    return [hand.hand for hand in poker_hands if hand == best_hand]