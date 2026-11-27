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
    |> Enum.sort(&compare_ranks/2)
    |> Enum.take(1)
    |> Enum.map(&hand_to_string/1)
  end

  defp hand_rank(hand) do
    ranks = hand |> Enum.map(&String.slice(&1, 0..1))
    suits = hand |> Enum.map(&String.slice(&1, 2..2))

    rank_counts = Enum.frequencies(ranks)
    suit_counts = Enum.frequencies(suits)

    straight_flush? = Enum.all?(suits, fn {_, count} -> count == 5 end) and is_straight(ranks)
    four_of_a_kind? = Enum.any?(rank_counts, fn {_, count} -> count == 4 end)
    full_house? = Enum.any?(rank_counts, fn {_, count} -> count == 3 end) and Enum.any?(rank_counts, fn {_, count} -> count == 2 end)
    flush? = Enum.all?(suits, fn {_, count} -> count == 5 end)
    straight? = is_straight(ranks)
    three_of_a_kind? = Enum.any?(rank_counts, fn {_, count} -> count == 3 end)
    two_pair? = Enum.any?(rank_counts, fn {_, count} -> count == 2 end) and Enum.any?(rank_counts, fn {_, count} -> count == 2 end)
    pair? = Enum.any?(rank_counts, fn {_, count} -> count == 2 end)
    high_card? = true

    {
      if(straight_flush?, do: 8, else: nil),
      if(four_of_a_kind?, do: 7, else: nil),
      if(full_house?, do: 6, else: nil),
      if(flush?, do: 5, else: nil),
      if(straight?, do: 4, else: nil),
      if(three_of_a_kind?, do: 3, else: nil),
      if(two_pair?, do: 2, else: nil),
      if(pair?, do: 1, else: nil),
      if(high_card?, do: 0, else: nil),
      ranks,
      suits
    }
  end

  defp is_straight(ranks) do
    ranks
    |> Enum.map(&rank_to_value/1)
    |> Enum.sort()
    |> Enum.chunk_every(2)
    |> Enum.all?(fn [a, b] -> b - a == 1 end)
  end

  defp rank_to_value(rank) do
    case rank do
      "2" -> 2
      "3" -> 3
      "4" -> 4
      "5" -> 5
      "6" -> 6
      "7" -> 7
      "8" -> 8
      "9" -> 9
      "10" -> 10
      "J" -> 11
      "Q" -> 12
      "K" -> 13
      "A" -> 14
    end
  end

  defp compare_ranks({rank1, _, _, _, _, _, _, _, _, _}, {rank2, _, _, _, _, _, _, _, _, _}) do
    rank1 > rank2
  end

  defp hand_to_string({_, _, _, _, _, _, _, _, ranks, suits}) do
    ranks
    |> Enum.map(&String.slice(&1, 0..1))
    |> Enum.zip(suits)
    |> Enum.map(&Enum.join/1)
  end
end