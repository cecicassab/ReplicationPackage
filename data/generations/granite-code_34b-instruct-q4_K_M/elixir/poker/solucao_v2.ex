defmodule Poker do
  @doc """
  Given a list of poker hands, return a list containing the highest scoring hand.

  If two or more hands tie, return the list of tied hands in the order they were received.

  The basic rules and hand rankings for Poker can be found at:

  https://en.wikipedia.org/wiki/List_of_poker_hands

  For this exercise, we'll consider the game to be using no Jokers,
  so five-of-a-kind hands will not be tested. We will also consider
  the game to be using multiple decks, so it is possible for multiple
  players to have identical cards.

  Aces can be used in low (A 2 3 4 5) or high (10 J Q K A) straights, but do not count as
  a high card in the former case.

  For example, (A 2 3 4 5) will lose to (2 3 4 5 6).

  You can also assume all inputs will be valid, and do not need to perform error checking
  when parsing card values. All hands will be a list of 5 strings, containing a number
  (or letter) for the rank, followed by the suit.

  Ranks (lowest to highest): 2 3 4 5 6 7 8 9 10 J Q K A
  Suits (order doesn't matter): C D H S

  Example hand: ~w(4S 5H 4C 5D 4H) # Full house, 5s over 4s
  """
  @spec best_hand(list(list(String.t()))) :: list(list(String.t()))
  def best_hand(hands) do
    hands
    |> Enum.map(&score_hand/1)
    |> Enum.max_by(&elem(&1, 0))
    |> elem(1)
  end

  defp score_hand(hand) do
    case classify_hand(hand) do
      {:high_card, _} -> {0, hand}
      {:pair, rank} -> {1, rank, hand}
      {:two_pair, rank1, rank2} -> {2, rank2, rank1, hand}
      {:three_of_a_kind, rank} -> {3, rank, hand}
      {:straight, rank} -> {4, rank, hand}
      {:flush, _} -> {5, hand}
      {:full_house, rank1, rank2} -> {6, rank2, rank1, hand}
      {:four_of_a_kind, rank} -> {7, rank, hand}
      {:straight_flush, rank} -> {8, rank, hand}
      {:royal_flush, _} -> {9, hand}
    end
  end

  defp classify_hand(hand) do
    suits = Enum.map(hand, &String.at(&1, -1))
    flush = suits |> Enum.uniq() |> length() == 1
    cards = Enum.map(hand, &String.slice(&1, 0, -1))
    ranks = Enum.map(cards, &String.to_integer/1)

    straight =
      if flush do
        straight_flush(ranks)
      else
        straight(ranks)
      end

    four_of_a_kind =
      if flush do
        four_of_a_kind(ranks)
      else
        four_of_a_kind(cards)
      end

    three_of_a_kind =
      if flush do
        three_of_a_kind(ranks)
      else
        three_of_a_kind(cards)
      end

    full_house =
      if flush do
        full_house(ranks)
      else
        full_house(cards)
      end

    two_pair =
      if flush do
        two_pair(ranks)
      else
        two_pair(cards)
      end

    pair =
      if flush do
        pair(ranks)
      else
        pair(cards)
      end

    high_card =
      if flush do
        high_card(ranks)
      else
        high_card(cards)
      end

    cond do
      straight && royal_flush(straight) -> {:royal_flush, straight}
      straight && flush -> {:straight_flush, straight}
      four_of_a_kind -> {:four_of_a_kind, four_of_a_kind}
      full_house -> {:full_house, full_house}
      flush -> {:flush, flush}
      straight -> {:straight, straight}
      three_of_a_kind -> {:three_of_a_kind, three_of_a_kind}
      two_pair -> {:two_pair, two_pair}
      pair -> {:pair, pair}
      true -> {:high_card, high_card}
    end
  end

  defp straight_flush([14, 5, 4, 3, 2]), do: 14
  defp straight_flush([10, 9, 8, 7, 6]), do: 10
  defp straight_flush([10, 11, 12, 5, 4]), do: 10
  defp straight_flush([10, 11, 12, 13, 2]), do: 10
  defp straight_flush([rank1, rank2, rank3, rank4, rank5])
       when rank1 + 4 == rank2 and rank2 + 4 == rank3 and rank3 + 4 == rank4 and rank4 + 4 == rank5,
       do: rank1
  defp straight_flush(_), do: false

  defp royal_flush(14), do: true
  defp royal_flush(_), do: false

  defp straight([14, 5, 4, 3, 2]), do: 14
  defp straight([10, 9, 8, 7, 6]), do: 10
  defp straight([10, 11, 12, 5, 4]), do: 10
  defp straight([10, 11, 12, 13, 2]), do: 10
  defp straight([rank1, rank2, rank3, rank4, rank5])
       when rank1 + 4 == rank2 and rank2 + 4 == rank3 and rank3 + 4 == rank4 and rank4 + 4 == rank5,
       do: rank1
  defp straight(_), do: false

  defp flush(hand) do
    hand
    |> Enum.map(&String.at(&1, -1))
    |> Enum.uniq()
    |> length() == 1
  end

  defp full_house([rank1, rank2, rank3, rank4, rank5])
       when rank1 == rank2 and rank3 == rank4 and rank3 != rank5,
       do: {rank3, rank1}
  defp full_house([rank1, rank2, rank3, rank4, rank5])
       when rank1 == rank3 and rank2 == rank4 and rank2 != rank5,
       do: {rank2, rank1}
  defp full_house(_), do: false

  defp four_of_a_kind([rank, rank, rank, rank, _]), do: rank
  defp four_of_a_kind([_, rank, rank, rank, rank]), do: rank
  defp four_of_a_kind(_), do: false

  defp three_of_a_kind([rank, rank, rank, _, _]), do: rank
  defp three_of_a_kind([_, rank, rank, rank, _]), do: rank
  defp three_of_a_kind([_, _, rank, rank, rank]), do: rank
  defp three_of_a_kind(_), do: false

  defp two_pair([rank1, rank1, rank2, rank2, _]), do: {rank2, rank1}
  defp two_pair([rank1, rank1, rank2, rank2, rank3]) when rank3 != rank1 and rank3 != rank2, do: {rank3, rank2}
  defp two_pair([_, rank1, rank1, rank2, rank2]), do: {rank2, rank1}
  defp two_pair([_, _, rank1, rank1, rank2]) when rank2 != rank1, do: {rank2, rank1}
  defp two_pair(_), do: false

  defp pair([rank, rank, _, _, _]), do: rank
  defp pair([_, rank, rank, _, _]), do: rank
  defp pair([_, _, rank, rank, _]), do: rank
  defp pair([_, _, _, rank, rank]), do: rank
  defp pair(_), do: false

  defp high_card([rank1, rank2, rank3, rank4, rank5]) do
    Enum.max([rank1, rank2, rank3, rank4, rank5])
  end
end