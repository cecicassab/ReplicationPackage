def best_hands(hands):
    def rank_hand(hand):
        ranks = {'2': 2, '3': 3, '4': 4, '5': 5, '6': 6, '7': 7, '8': 8, '9': 9, 'T': 10, 'J': 11, 'Q': 12, 'K': 13, 'A': 14}
        suits = {'C': 'Clubs', 'D': 'Diamonds', 'H': 'Hearts', 'S': 'Spades'}

        cards = sorted(hand, key=lambda card: ranks[card[0]])
        ranks_list = [ranks[card[0]] for card in cards]
        suits_list = [suits[card[1]] for card in cards]

        # Check for Royal Flush
        if all(rank in ranks_list for rank in [10, 11, 12, 13, 14]) and len(set(suits_list)) == 1:
            return 10

        # Check for Straight Flush
        if len(set(suits_list)) == 1 and (ranks_list == list(range(min(ranks_list), max(ranks_list) + 1)) or
                                         ranks_list == [2, 3, 4, 5, 14]):
            return 9

        # Check for Four of a Kind
        if ranks_list.count(ranks_list[0]) == 4 or ranks_list.count(ranks_list[-1]) == 4:
            return 8

        # Check for Full House
        if ranks_list.count(ranks_list[0]) == 3 and ranks_list.count(ranks_list[-1]) == 2:
            return 7
        if ranks_list.count(ranks_list[0]) == 2 and ranks_list.count(ranks_list[-1]) == 3:
            return 7

        # Check for Flush
        if len(set(suits_list)) == 1:
            return 6

        # Check for Straight
        if ranks_list == list(range(min(ranks_list), max(ranks_list) + 1)) or ranks_list == [2, 3, 4, 5, 14]:
            return 5

        # Check for Three of a Kind
        for rank in ranks_list:
            if ranks_list.count(rank) == 3:
                return 4

        # Check for Two Pair
        two_pair_count = 0
        for rank in ranks_list:
            if ranks_list.count(rank) == 2:
                two_pair_count += 1
        if two_pair_count == 2:
            return 3

        # Check for One Pair
        for rank in ranks_list:
            if ranks_list.count(rank) == 2:
                return 2

        # High Card
        return 1

    ranked_hands = [(rank_hand(hand), hand) for hand in hands]
    return [hand for _, hand in sorted(ranked_hands, reverse=True)]