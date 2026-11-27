def best_hands(hands):
    def rank_hand(hand):
        ranks = {'2': 2, '3': 3, '4': 4, '5': 5, '6': 6, '7': 7, '8': 8, '9': 9, 'T': 10, 'J': 11, 'Q': 12, 'K': 13, 'A': 14}
        suits = {'C': 'Clubs', 'D': 'Diamonds', 'H': 'Hearts', 'S': 'Spades'}

        cards = sorted(hand, key=lambda card: ranks[card[0]])
        ranks_list = [ranks[card[0]] for card in cards]
        suits_list = [suits[card[1]] for card in cards]

        # Check for Straight Flush
        if len(set(suits_list)) == 1 and all(ranks_list[i] + 1 == ranks_list[i + 1] for i in range(4)):
            return 8, ranks_list[-1]

        # Check for Four of a Kind
        for rank in ranks_list:
            if ranks_list.count(rank) == 4:
                return 7, rank

        # Check for Full House
        for rank in ranks_list:
            if ranks_list.count(rank) == 3:
                for other_rank in ranks_list:
                    if ranks_list.count(other_rank) == 2:
                        return 6, rank

        # Check for Flush
        if len(set(suits_list)) == 1:
            return 5, ranks_list[-1]

        # Check for Straight
        if all(ranks_list[i] + 1 == ranks_list[i + 1] for i in range(4)):
            return 4, ranks_list[-1]

        # Check for Three of a Kind
        for rank in ranks_list:
            if ranks_list.count(rank) == 3:
                return 3, rank

        # Check for Two Pair
        pairs = []
        for rank in ranks_list:
            if ranks_list.count(rank) == 2:
                pairs.append(rank)
        if len(pairs) == 2:
            return 2, max(pairs)

        # Check for One Pair
        for rank in ranks_list:
            if ranks_list.count(rank) == 2:
                return 1, rank

        # High Card
        return 0, ranks_list[-1]

    ranked_hands = [rank_hand(hand) for hand in hands]
    best_hands = sorted(ranked_hands, reverse=True)
    return [hands[i] for i, rank in enumerate(ranked_hands) if rank == best_hands[0]]