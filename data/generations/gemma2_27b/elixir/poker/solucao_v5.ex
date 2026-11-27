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
    Enum.sort_by(hands, &hand_rank/1) |> Enum.chunk_while(fn
      {_, current_rank}, {_, next_rank} ->
        if current_rank == next_rank do
          :cont
        else
          :reducer
        end
    end) |> Enum.map(&hd/1)
  end

  defp hand_rank(hand) do
    ranks = Enum.map(hand, &String.to_integer(String.at(&1, 0)))
    suits = Enum.map(hand, &String.at(&1, 1))

    case {ranks |> Enum.sort(), suits |> Enum.uniq()} do
      {[r1, r2, r3, r4, r5], _suits} when r1 == r2 && r2 == r3 && r3 == r4 && r4 == r5 -> 9 # Five of a kind
      {[r1, r2, r3, r4, r5], _suits} when r1 == r2 && r2 == r3 && r3 == r4 || r2 == r3 && r3 == r4 && r4 == r5 -> 8 # Four of a kind
      {[r1, r2, r3, r4, r5], _suits} when (r1 == r2 && r2 == r3 && r3 == r4) || (r2 == r3 && r3 == r4 && r4 == r5) -> 7 # Full house
      {[r1, r2, r3, r4, r5], _suits} when (r1 == r2 && r3 == r4 && r4 == r5) || (r1 == r3 && r2 == r4 && r4 == r5) || (r1 == r4 && r2 == r3 && r3 == r5) -> 7 # Full house
      {[r1, r2, r3, r4, r5], _suits} when r1 + 1 == r2 && r2 + 1 == r3 && r3 + 1 == r4 && r4 + 1 == r5 -> 6 # Straight
      {[r1, r2, r3, r4, r5], _suits} when r1 == 2 && r2 == 3 && r3 == 4 && r4 == 5 && r5 == 14 -> 6 # Ace low straight
      {[r1, r2, r3, r4, r5], _suits} when length(Enum.uniq(ranks)) == 5 -> 5 # High card
      {[r1, r2, r3, r4, r5], _suits} when length(Enum.uniq(ranks)) == 4 -> 4 # One pair
      {[r1, r2, r3, r4, r5], _suits} when length(Enum.uniq(ranks)) == 3 -> 3 # Two pair
      {[r1, r2, r3, r4, r5], _suits} when length(Enum.uniq(ranks)) == 2 -> 2 # Three of a kind
      _ -> 1 # High card
    end
  end
end