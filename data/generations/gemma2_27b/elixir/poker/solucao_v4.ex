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
    ranks = Enum.map(hand, &String.at(&1, 0) |> String.to_atom)
    suits = Enum.map(hand, &String.at(&1, 1) |> String.to_atom)

    case {ranks |> Enum.uniq |> length, ranks |> Enum.sort} do
      {1, [rank | _]} ->
        case Enum.member?(ranks, :A) do
          true ->
            :royal_flush
          false ->
            :straight_flush
        end
      {2, _} ->
        :four_of_a_kind
      {3, _} ->
        case Enum.frequencies(ranks) |> Enum.any?(&elem(&1, 1) == 3) do
          true ->
            :full_house
          false ->
            :three_of_a_kind
        end
      {4, _} ->
        :two_pair
      {5, ranks} ->
        case Enum.member?(ranks, :A) and Enum.member?(ranks, :2) and Enum.member?(ranks, :3) and Enum.member?(ranks, :4) and Enum.member?(ranks, :5) do
          true ->
            :straight
          false ->
            case Enum.sort(ranks) == [ :2, :3, :4, :5, :6] or
                  Enum.sort(ranks) == [ :3, :4, :5, :6, :7] or
                  Enum.sort(ranks) == [ :4, :5, :6, :7, :8] or
                  Enum.sort(ranks) == [ :5, :6, :7, :8, :9] or
                  Enum.sort(ranks) == [ :6, :7, :8, :9, :10] or
                  Enum.sort(ranks) == [ :7, :8, :9, :10, :J] or
                  Enum.sort(ranks) == [ :8, :9, :10, :J, :Q] or
                  Enum.sort(ranks) == [ :9, :10, :J, :Q, :K] or
                  Enum.sort(ranks) == [ :10, :J, :Q, :K, :A] do
              true ->
                :straight
              false ->
                case Enum.uniq(suits) |> length do
                  1 ->
                    :flush
                  _ ->
                    :high_card
                end
            end
        end
    end
  end
end