def best_hands(hands):
    def rank_hand(hand):
        ranks = {'2': 2, '3': 3, '4': 4, '5': 5, '6': 6, '7': 7, '8': 8, '9': 9, 'T': 10, 'J': 11, 'Q': 12, 'K': 13, 'A': 14}
        suits = {'C': 0, 'D': 1, 'H': 2, 'S': 3}

        cards = sorted(hand, key=lambda card: ranks[card[0]])
        card_ranks = [ranks[card[0]] for card in cards]
        card_suits = [suits[card[1]] for card in cards]

        # Check for Straight Flush
        if all(card_suits[i] == card_suits[0] for i in range(len(card_suits))) and all(card_ranks[i] == card_ranks[i - 1] + 1 for i in range(1, len(card_ranks))):
            return 9, card_ranks[-1]

        # Check for Four of a Kind
        for rank in card_ranks:
            if card_ranks.count(rank) == 4:
                return 8, rank

        # Check for Full House
        for rank in card_ranks:
            if card_ranks.count(rank) == 3:
                for other_rank in card_ranks:
                    if other_rank != rank and card_ranks.count(other_rank) == 2:
                        return 7, rank

        # Check for Flush
        if all(card_suits[i] == card_suits[0] for i in range(len(card_suits))):
            return 6, max(card_ranks)

        # Check for Straight
        if all(card_ranks[i] == card_ranks[i - 1] + 1 for i in range(1, len(card_ranks))):
            return 5, card_ranks[-1]

        # Check for Three of a Kind
        for rank in card_ranks:
            if card_ranks.count(rank) == 3:
                return 4, rank

        # Check for Two Pair
        pairs = []
        for rank in card_ranks:
            if card_ranks.count(rank) == 2:
                pairs.append(rank)
        if len(pairs) == 2:
            return 3, max(pairs)

        # Check for One Pair
        for rank in card_ranks:
            if card_ranks.count(rank) == 2:
                return 2, rank

        # High Card
        return 1, max(card_ranks)

    ranked_hands = [rank_hand(hand) for hand in hands]
    best_hand_rank = max(ranked_hands)
    return [hand for hand, rank in zip(hands, ranked_hands) if rank == best_hand_rank]