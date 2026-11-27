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
    |> Enum.sort(&compare_hands/2)
    |> Enum.take(1)
    |> Enum.map(&hand_to_string/1)
  end

  defp hand_rank(hand) do
    ranks = hand |> Enum.map(&rank_to_value/1)
    suits = hand |> Enum.map(&String.slice(&1, -1))

    straight_flush = straight_flush?(ranks, suits)
    four_of_a_kind = four_of_a_kind?(ranks)
    full_house = full_house?(ranks)
    flush = flush?(suits)
    straight = straight?(ranks)
    three_of_a_kind = three_of_a_kind?(ranks)
    two_pair = two_pair?(ranks)
    one_pair = one_pair?(ranks)
    high_card = Enum.max(ranks)

    {
      case do
        ^straight_flush -> {:straight_flush, high_card}
        ^four_of_a_kind -> {:four_of_a_kind, four_of_a_kind}
        ^full_house -> {:full_house, full_house}
        ^flush -> {:flush, high_card}
        ^straight -> {:straight, high_card}
        ^three_of_a_kind -> {:three_of_a_kind, three_of_a_kind}
        ^two_pair -> {:two_pair, two_pair}
        ^one_pair -> {:one_pair, one_pair}
        true -> {:high_card, high_card}
      end,
      ranks
    }
  end

  defp compare_hands({{type1, rank1}, _ranks1}, {{type2, rank2}, _ranks2}) do
    case {type1, type2} do
      {:straight_flush, _} -> true
      {:four_of_a_kind, _} -> true
      {:full_house, _} -> true
      {:flush, _} -> true
      {:straight, _} -> true
      {:three_of_a_kind, _} -> true
      {:two_pair, _} -> true
      {:one_pair, _} -> true
      {:high_card, _} -> rank1 >= rank2
      _ -> false
    end
  end

  defp hand_to_string({{type, rank}, _ranks}) do
    case type do
      :straight_flush -> "Straight Flush"
      :four_of_a_kind -> "Four of a Kind"
      :full_house -> "Full House"
      :flush -> "Flush"
      :straight -> "Straight"
      :three_of_a_kind -> "Three of a Kind"
      :two_pair -> "Two Pair"
      :one_pair -> "One Pair"
      :high_card -> "High Card"
    end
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

  defp straight_flush?(ranks, suits) do
    length(Enum.uniq(suits)) == 1 and straight?(ranks)
  end

  defp four_of_a_kind?(ranks) do
    Enum.any?(Enum.frequencies(ranks), fn {_, count} -> count == 4 end)
  end

  defp full_house?(ranks) do
    Enum.any?(Enum.frequencies(ranks), fn {_, count} -> count == 3 end) and Enum.any?(Enum.frequencies(ranks), fn {_, count} -> count == 2 end)
  end

  defp flush?(suits) do
    length(Enum.uniq(suits)) == 1
  end

  defp straight?(ranks) do
    sorted_ranks = Enum.sort(ranks)
    Enum.any?(0..(length(sorted_ranks) - 5), fn i -> Enum.all?(0..4, fn j -> Enum.at(sorted_ranks, i + j) == Enum.at(sorted_ranks, i) + j end) end)
  end

  defp three_of_a_kind?(ranks) do
    Enum.any?(Enum.frequencies(ranks), fn {_, count} -> count == 3 end)
  end

  defp two_pair?(ranks) do
    Enum.any?(Enum.frequencies(ranks), fn {_, count} -> count == 2 end) and Enum.any?(Enum.frequencies(ranks), fn {_, count} -> count == 2 end)
  end

  defp one_pair?(ranks) do
    Enum.any?(Enum.frequencies(ranks), fn {_, count} -> count == 2 end)
  end
end