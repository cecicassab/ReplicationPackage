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
    |> Enum.map(&hand_rank/1)
    |> Enum.sort_by(& &1.rank, :desc)
    |> Enum.group_by(& &1.rank)
    |> Map.values()
    |> List.first()
  end

  defp hand_rank(hand) do
    ranks = hand |> Enum.map(&String.to_charlist/1) |> Enum.map(&rank_value/1)
    suits = hand |> Enum.map(&String.to_charlist/1) |> Enum.map(&String.at/1)

    straight_flush = straight_flush?(ranks, suits)
    four_of_a_kind = four_of_a_kind?(ranks)
    full_house = full_house?(ranks)
    flush = flush?(suits)
    straight = straight?(ranks)
    three_of_a_kind = three_of_a_kind?(ranks)
    two_pair = two_pair?(ranks)
    one_pair = one_pair?(ranks)
    high_card = high_card(ranks)

    rank = cond do
      straight_flush -> 10
      four_of_a_kind -> 9
      full_house -> 8
      flush -> 7
      straight -> 6
      three_of_a_kind -> 5
      two_pair -> 4
      one_pair -> 3
      true -> 2
    end

    %{rank: rank, hand: hand, straight_flush: straight_flush, four_of_a_kind: four_of_a_kind, full_house: full_house, flush: flush, straight: straight, three_of_a_kind: three_of_a_kind, two_pair: two_pair, one_pair: one_pair, high_card: high_card}
  end

  defp rank_value(rank) when rank in ?2..?9, do: rank - ?0
  defp rank_value(?T), do: 10
  defp rank_value(?J), do: 11
  defp rank_value(?Q), do: 12
  defp rank_value(?K), do: 13
  defp rank_value(?A), do: 14

  defp straight_flush?(ranks, suits), do: straight?(ranks) and flush?(suits)
  defp four_of_a_kind?(ranks), do: Enum.any?(ranks, fn rank -> Enum.count(ranks, &(&1 == rank)) == 4 end)
  defp full_house?(ranks), do: Enum.any?(ranks, fn rank -> Enum.count(ranks, &(&1 == rank)) == 3 end) and Enum.any?(ranks, fn rank -> Enum.count(ranks, &(&1 == rank)) == 2 end)
  defp flush?(suits), do: Enum.all?(suits, &(&1 == Enum.at(suits, 0)))
  defp straight?(ranks), do: Enum.any?(ranks, fn rank -> Enum.all?(ranks, fn r -> r == rank or r == rank - 1 end) end)
  defp three_of_a_kind?(ranks), do: Enum.any?(ranks, fn rank -> Enum.count(ranks, &(&1 == rank)) == 3 end)
  defp two_pair?(ranks), do: Enum.any?(ranks, fn rank -> Enum.count(ranks, &(&1 == rank)) == 2 end) and Enum.any?(ranks, fn rank -> Enum.count(ranks, &(&1 == rank)) == 2 end)
  defp one_pair?(ranks), do: Enum.any?(ranks, fn rank -> Enum.count(ranks, &(&1 == rank)) == 2 end)
  defp high_card(ranks), do: Enum.max(ranks)
end