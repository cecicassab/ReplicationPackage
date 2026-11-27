from collections import Counter

class PokerHand:
    RANKS = '23456789TJQKA'
    VALUES = {rank: index for index, rank in enumerate(RANKS)}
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
        self.is_flush = len(set(self.suits)) == 1
        self.is_straight = self._is_straight(self.ranks)

    def _parse_hand(self, hand):
        ranks = []
        suits = []
        for card in hand.split():
            rank, suit = card[0], card[1]
            ranks.append(self.VALUES[rank])
            suits.append(suit)
        return sorted(ranks), suits

    def _is_straight(self, ranks):
        return (max(ranks) - min(ranks) == 4) and len(set(ranks)) == 5

    def evaluate(self):
        if self.is_flush and self.is_straight:
            if max(self.ranks) == self.VALUES['A']:
                return self.HAND_RANKS['royal_flush'], self.ranks
            return self.HAND_RANKS['straight_flush'], self.ranks
        if self.rank_counts.most_common(1)[0][1] == 4:
            return self.HAND_RANKS['four_of_a_kind'], self.rank_counts.most_common(1)[0][0]
        if self.rank_counts.most_common(2)[0][1] == 3 and self.rank_counts.most_common(2)[1][1] == 2:
            return self.HAND_RANKS['full_house'], self.rank_counts.most_common(2)[0][0]
        if self.is_flush:
            return self.HAND_RANKS['flush'], self.ranks
        if self.is_straight:
            return self.HAND_RANKS['straight'], self.ranks
        if self.rank_counts.most_common(1)[0][1] == 3:
            return self.HAND_RANKS['three_of_a_kind'], self.rank_counts.most_common(1)[0][0]
        if self.rank_counts.most_common(2)[0][1] == 2 and self.rank_counts.most_common(2)[1][1] == 2:
            return self.HAND_RANKS['two_pair'], self.rank_counts.most_common(2)[0][0], self.rank_counts.most_common(2)[1][0]
        if self.rank_counts.most_common(1)[0][1] == 2:
            return self.HAND_RANKS['one_pair'], self.rank_counts.most_common(1)[0][0]
        return self.HAND_RANKS['high_card'], self.ranks

def best_hands(hands):
    poker_hands = [PokerHand(hand) for hand in hands]
    evaluated_hands = [(hand.evaluate(), hand) for hand in poker_hands]
    best_rank = max(evaluated_hands, key=lambda x: x[0])[0]
    best_hands = [hand.hand for rank, hand in evaluated_hands if rank == best_rank]
    return best_hands