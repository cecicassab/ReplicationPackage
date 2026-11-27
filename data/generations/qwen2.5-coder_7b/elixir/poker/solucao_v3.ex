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
    |> Enum.reverse()
    |> Enum.take_while(&(&1 == hd(&1)))
  end

  defp hand_rank(hand) do
    ranks = hand |> Enum.map(&String.slice(&1, 0..-2))
    suits = hand |> Enum.map(&String.slice(&1, -1))

    rank_counts = Enum.frequencies(ranks)
    suit_counts = Enum.frequencies(suits)

    straight? = is_straight(ranks)
    flush? = Map.get(suit_counts, Enum.at(suits, 0), 0) == 5

    case {rank_counts, straight?, flush?} do
      {%{"2" => 5}, _, _} -> {:five_of_a_kind, "2"}
      {%{"3" => 5}, _, _} -> {:five_of_a_kind, "3"}
      {%{"4" => 5}, _, _} -> {:five_of_a_kind, "4"}
      {%{"5" => 5}, _, _} -> {:five_of_a_kind, "5"}
      {%{"6" => 5}, _, _} -> {:five_of_a_kind, "6"}
      {%{"7" => 5}, _, _} -> {:five_of_a_kind, "7"}
      {%{"8" => 5}, _, _} -> {:five_of_a_kind, "8"}
      {%{"9" => 5}, _, _} -> {:five_of_a_kind, "9"}
      {%{"10" => 5}, _, _} -> {:five_of_a_kind, "10"}
      {%{"J" => 5}, _, _} -> {:five_of_a_kind, "J"}
      {%{"Q" => 5}, _, _} -> {:five_of_a_kind, "Q"}
      {%{"K" => 5}, _, _} -> {:five_of_a_kind, "K"}
      {%{"A" => 5}, _, _} -> {:five_of_a_kind, "A"}
      {%{"2" => 4}, _, _} -> {:four_of_a_kind, "2"}
      {%{"3" => 4}, _, _} -> {:four_of_a_kind, "3"}
      {%{"4" => 4}, _, _} -> {:four_of_a_kind, "4"}
      {%{"5" => 4}, _, _} -> {:four_of_a_kind, "5"}
      {%{"6" => 4}, _, _} -> {:four_of_a_kind, "6"}
      {%{"7" => 4}, _, _} -> {:four_of_a_kind, "7"}
      {%{"8" => 4}, _, _} -> {:four_of_a_kind, "8"}
      {%{"9" => 4}, _, _} -> {:four_of_a_kind, "9"}
      {%{"10" => 4}, _, _} -> {:four_of_a_kind, "10"}
      {%{"J" => 4}, _, _} -> {:four_of_a_kind, "J"}
      {%{"Q" => 4}, _, _} -> {:four_of_a_kind, "Q"}
      {%{"K" => 4}, _, _} -> {:four_of_a_kind, "K"}
      {%{"A" => 4}, _, _} -> {:four_of_a_kind, "A"}
      {%{"2" => 3}, _, _} -> {:three_of_a_kind, "2"}
      {%{"3" => 3}, _, _} -> {:three_of_a_kind, "3"}
      {%{"4" => 3}, _, _} -> {:three_of_a_kind, "4"}
      {%{"5" => 3}, _, _} -> {:three_of_a_kind, "5"}
      {%{"6" => 3}, _, _} -> {:three_of_a_kind, "6"}
      {%{"7" => 3}, _, _} -> {:three_of_a_kind, "7"}
      {%{"8" => 3}, _, _} -> {:three_of_a_kind, "8"}
      {%{"9" => 3}, _, _} -> {:three_of_a_kind, "9"}
      {%{"10" => 3}, _, _} -> {:three_of_a_kind, "10"}
      {%{"J" => 3}, _, _} -> {:three_of_a_kind, "J"}
      {%{"Q" => 3}, _, _} -> {:three_of_a_kind, "Q"}
      {%{"K" => 3}, _, _} -> {:three_of_a_kind, "K"}
      {%{"A" => 3}, _, _} -> {:three_of_a_kind, "A"}
      {%{"2" => 2}, _, _} -> {:two_pair, "2"}
      {%{"3" => 2}, _, _} -> {:two_pair, "3"}
      {%{"4" => 2}, _, _} -> {:two_pair, "4"}
      {%{"5" => 2}, _, _} -> {:two_pair, "5"}
      {%{"6" => 2}, _, _} -> {:two_pair, "6"}
      {%{"7" => 2}, _, _} -> {:two_pair, "7"}
      {%{"8" => 2}, _, _} -> {:two_pair, "8"}
      {%{"9" => 2}, _, _} -> {:two_pair, "9"}
      {%{"10" => 2}, _, _} -> {:two_pair, "10"}
      {%{"J" => 2}, _, _} -> {:two_pair, "J"}
      {%{"Q" => 2}, _, _} -> {:two_pair, "Q"}
      {%{"K" => 2}, _, _} -> {:two_pair, "K"}
      {%{"A" => 2}, _, _} -> {:two_pair, "A"}
      {%{"2" => 1}, _, _} -> {:one_pair, "2"}
      {%{"3" => 1}, _, _} -> {:one_pair, "3"}
      {%{"4" => 1}, _, _} -> {:one_pair, "4"}
      {%{"5" => 1}, _, _} -> {:one_pair, "5"}
      {%{"6" => 1}, _, _} -> {:one_pair, "6"}
      {%{"7" => 1}, _, _} -> {:one_pair, "7"}
      {%{"8" => 1}, _, _} -> {:one_pair, "8"}
      {%{"9" => 1}, _, _} -> {:one_pair, "9"}
      {%{"10" => 1}, _, _} -> {:one_pair, "10"}
      {%{"J" => 1}, _, _} -> {:one_pair, "J"}
      {%{"Q" => 1}, _, _} -> {:one_pair, "Q"}
      {%{"K" => 1}, _, _} -> {:one_pair, "K"}
      {%{"A" => 1}, _, _} -> {:one_pair, "A"}
      _ when straight? and flush? -> {:straight_flush, Enum.max(ranks)}
      _ when straight? -> {:straight, Enum.max(ranks)}
      _ when flush? -> {:flush, Enum.max(ranks)}
      _ -> {:high_card, Enum.max(ranks)}
    end
  end

  defp compare_hands({rank1, _}, {rank2, _}) do
    ranks = ["2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K", "A"]
    Enum.index(ranks, rank1) <= Enum.index(ranks, rank2)
  end

  defp is_straight(ranks) do
    ranks = Enum.map(ranks, fn rank ->
      case rank do
        "A" -> 14
        "K" -> 13
        "Q" -> 12
        "J" -> 11
        "10" -> 10
        _ -> String.to_integer(rank)
      end
    end)

    Enum.sort(ranks) == Enum.min(ranks)..Enum.max(ranks) or
      Enum.sort(ranks) == [2, 3, 4, 5, 14]
  end
end