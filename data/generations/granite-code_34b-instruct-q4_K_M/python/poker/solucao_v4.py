def best_hands(hands):
    return max(hands, key=lambda hand: hand_rank(hand))

def hand_rank(hand):
    return (hand_flush(hand),
            hand_num_pairs(hand),
            hand_num_high_cards(hand))

def hand_flush(hand):
    suit = hand[0][0]
    return all(card[0] == suit for card in hand)

def hand_num_pairs(hand):
    return len([pair for pair in hand if hand.count(pair) == 2])

def hand_num_high_cards(hand):
    return len(hand) - hand_num_pairs(hand)