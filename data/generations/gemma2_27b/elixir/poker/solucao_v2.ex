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
    Enum.sort_by(hands, &hand_rank/1) |> Enum.chunk_while(fn {a}, {b} -> hand_rank(a) == hand_rank(b) end) |> Enum.map(&hd/1)
  end

  defp hand_rank(hand) do
    cards = Enum.map(hand, &parse_card/1)
    ranks = Enum.sort_by(cards, &elem(&1, 0))
    suits = Enum.map(cards, &elem(&1, 1))

    case {is_straight(ranks), is_flush(suits)} do
      {true, true} -> straight_flush_rank(ranks)
      {_, true} -> flush_rank(ranks)
      {true, _} -> straight_rank(ranks)
      _ ->
        case Enum.frequencies(Enum.map(ranks, &elem(&1, 0))) do
          %{^rank => 4} -> four_of_a_kind_rank(rank)
          %{^rank1 => 3, ^rank2 => 2} -> full_house_rank(rank1, rank2)
          %{^rank => 3} -> three_of_a_kind_rank(rank)
          %{^rank1 => 2, ^rank2 => 2} -> two_pair_rank(rank1, rank2)
          %{^rank => 2} -> one_pair_rank(rank)
          _ -> high_card_rank(ranks)
        end
    end
  end

  defp parse_card(card) do
    rank = case card do
      "2" <> _ -> 2
      "3" <> _ -> 3
      "4" <> _ -> 4
      "5" <> _ -> 5
      "6" <> _ -> 6
      "7" <> _ -> 7
      "8" <> _ -> 8
      "9" <> _ -> 9
      "10" <> _ -> 10
      "J" <> _ -> 11
      "Q" <> _ -> 12
      "K" <> _ -> 13
      "A" <> _ -> 14
    end
    suit = case card do
      _ <> "C" -> :clubs
      _ <> "D" -> :diamonds
      _ <> "H" -> :hearts
      _ <> "S" -> :spades
    end
    {rank, suit}
  end

  defp is_straight(ranks) do
    Enum.all?(Enum.zip(ranks, Enum.drop(ranks, 1)), fn {a, b} -> abs(a - b) == 1 end) ||
      Enum.all?(Enum.zip(ranks, Enum.drop(ranks, 1)), fn {a, b} -> a == 14 and b == 2 end)
  end

  defp is_flush(suits) do
    Enum.all?(suits, &(&1 == hd(suits)))
  end

  defp straight_flush_rank(ranks) do
    case Enum.member?(ranks, {14, _}) do
      true -> 9
      false -> 8
    end
  end

  defp flush_rank(ranks) do
    5
  end

  defp straight_rank(ranks) do
    case Enum.member?(ranks, {14, _}) do
      true -> 4
      false -> 4
    end
  end

  defp four_of_a_kind_rank(rank) do
    7
  end

  defp full_house_rank(rank1, rank2) do
    6
  end

  defp three_of_a_kind_rank(rank) do
    3
  end

  defp two_pair_rank(rank1, rank2) do
    2
  end

  defp one_pair_rank(rank) do
    1
  end

  defp high_card_rank(ranks) do
    0
  end
end