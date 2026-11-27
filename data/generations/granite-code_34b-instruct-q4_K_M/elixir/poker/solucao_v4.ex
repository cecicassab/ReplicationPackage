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
    |> Enum.map(&rank_hand/1)
    |> Enum.max_by(& &1.value)
    |> find_best_ hands(hands)
  end

  defp find_best_hands(rank, hands) do
    hands
    |> Enum.filter(&(&1 == rank.cards))
  end

  defp rank_hand(hand) do
    rank =
      case straight?(hand) do
        true ->
          case high_straight?(hand) do
            true -> :high_straight
            false -> :straight
          end

        false ->
          case flush?(hand) do
            true -> :flush
            false -> :other
          end
      end

    %Hand{value: rank, cards: hand}
  end

  defp straight?(hand) do
    hand
    |> Enum.map(&rank/1)
    |> Enum.sort()
    |> Enum.chunk_every(2, 1, :discard)
    |> Enum.all?(fn
      [a, b] -> a == b - 1
      _ -> false
    end)
  end

  defp high_straight?(hand) do
    hand
    |> Enum.map(&rank/1)
    |> Enum.sort()
    |> Enum.chunk_every(2, 1, :discard)
    |> Enum.all?(fn
      [a, b] -> a == b - 1
      _ -> false
    end)
  end

  defp flush?(hand) do
    hand
    |> Enum.chunk_every(5)
    |> Enum.all?(fn
      [a, b, c, d, e] -> suit(a) == suit(b) && suit(b) == suit(c) && suit(c) == suit(d) && suit(d) == suit(e)
      _ -> false
    end)
  end

  defp rank(card) do
    case String.first(card) do
      "A" -> 14
      "K" -> 13
      "Q" -> 12
      "J" -> 11
      "T" -> 10
      "9" -> 9
      "8" -> 8
      "7" -> 7
      "6" -> 6
      "5" -> 5
      "4" -> 4
      "3" -> 3
      "2" -> 2
      _ -> 0
    end
  end

  defp suit(card) do
    case String.last(card) do
      "S" -> :spades
      "D" -> :diamonds
      "H" -> :hearts
      "C" -> :clubs
    end
  end
end

defmodule Hand do
  defstruct value: nil, cards: []
end