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
      {:flush, suit} -> {5, suit, hand}
      {:full_house, rank1, rank2} -> {6, rank2, rank1, hand}
      {:four_of_a_kind, rank} -> {7, rank, hand}
      {:straight_flush, suit, rank} -> {8, suit, rank, hand}
      {:royal_flush, suit} -> {9, suit, hand}
    end
  end

  defp classify_hand(hand) do
    # ...
  end
end