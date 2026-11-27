def best_hands(hands):
    return max(hands, key=lambda hand: hand.value)