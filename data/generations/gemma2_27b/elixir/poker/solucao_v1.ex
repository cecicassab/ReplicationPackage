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
    Enum.sort_by(hands, &hand_rank/1) |> Enum.chunk_by(&hand_rank/1) |> Enum.map(&hd/1)
  end

  defp hand_rank(hand) do
    cards = Enum.map(hand, &parse_card/1)
    ranks = Enum.sort(Enum.map(cards, & &1.rank))
    suits = Enum.map(cards, & &1.suit)

    case {ranks, suits} do
      {[r1, r2, r3, r4, r5], _} when r1 == r2 && r2 == r3 && r3 == r4 && r4 == r5 ->
        :five_of_a_kind
      {[r1, r2, r3, r4, r5], _} when r1 == r2 && r2 == r3 && r3 == r4 || r2 == r3 && r3 == r4 && r4 == r5 ->
        :four_of_a_kind
      {[r1, r2, r3, r4, r5], _} when (r1 == r2 && r2 == r3 && r4 == r5) || (r1 == r2 && r3 == r4 && r4 == r5) ->
        :full_house
      {[r1, r2, r3, r4, r5], _} when r2 == r3 && r3 == r4 && Enum.member?(ranks, r1) && Enum.member?(ranks, r5) ->
        :three_of_a_kind
      {[r1, r2, r3, r4, r5], _} when (r1 == r2 && r3 == r4) || (r2 == r3 && r4 == r5) ->
        :two_pair
      {[r1, r2, r3, r4, r5], _} when r1 == r2 || r2 == r3 || r3 == r4 || r4 == r5 ->
        :one_pair
      {[r1, r2, r3, r4, r5], _} ->
        case is_straight?(ranks) do
          true -> :straight
          false -> case is_flush?(suits) do
            true -> :flush
            false -> :high_card
          end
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
    suit = String.last(card)
    %Card{rank: rank, suit: suit}
  end

  defp is_straight?(ranks) do
    Enum.all?(ranks, &(&1 in 2..14)) && Enum.reduce(ranks, 0, fn rank, acc -> acc + rank end) == 60
  end

  defp is_flush?(suits) do
    Enum.all?(suits, &(&1 == hd(suits)))
  end
end

defstruct [:rank, :suit]