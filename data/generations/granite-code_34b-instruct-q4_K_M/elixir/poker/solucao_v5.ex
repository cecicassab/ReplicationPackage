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
    |> Enum.max_by(& &1.rank)
    |> case do
      %{rank: rank} when rank in [:high_card, :one_pair, :two_pair, :three_of_a_kind, :straight, :flush, :full_house, :four_of_a_kind, :straight_flush] ->
        hands
        |> Enum.filter(&(&1 == best_hand_from_group(rank, &1)))

      %{rank: :royal_flush} ->
        hands
        |> Enum.filter(&(&1 == best_hand_from_group(:straight_flush, &1)))
    end
  end

  defp best_hand_from_group(rank, hand) do
    hand
    |> Enum.group_by(& &1)
    |> Enum.filter(fn {_rank, cards} -> length(cards) == rank_to_count(rank) end)
    |> Enum.sort_by(fn {rank, _cards} -> rank_to_value(rank) end)
    |> List.last()
    |> elem(1)
    |> Enum.sort()
  end

  defp rank_hand(hand) do
    hand
    |> Enum.group_by(& &1)
    |> Enum.sort_by(fn {_rank, cards} -> length(cards) end)
    |> case do
      [{_rank, cards} | _] when length(cards) == 4 ->
        %{rank: :four_of_a_kind, cards: cards}

      [{rank, cards} | _] when length(cards) == 3 ->
        case Enum.sort(cards) do
          [_, _, _, rank, rank] ->
            %{rank: :full_house, cards: cards}

          _ ->
            %{rank: :three_of_a_kind, cards: cards}
        end

      [{rank, cards} | _] when length(cards) == 2 ->
        case Enum.sort(cards) do
          [_, rank, rank, rank, rank] ->
            %{rank: :royal_flush, cards: cards}

          [_, _, rank, rank, rank] ->
            %{rank: :straight_flush, cards: cards}

          _ ->
            case Enum.sort(cards) do
              [_, rank, rank, _, _] ->
                %{rank: :two_pair, cards: cards}

              [_, rank, rank, rank, _] ->
                %{rank: :one_pair, cards: cards}

              _ ->
                %{rank: :high_card, cards: cards}
            end
        end

      _ ->
        %{rank: :straight, cards: hand}
    end
  end

  defp rank_to_count(:high_card), do: 1
  defp rank_to_count(:one_pair), do: 2
  defp rank_to_count(:two_pair), do: 3
  defp rank_to_count(:three_of_a_kind), do: 4
  defp rank_to_count(:straight), do: 5
  defp rank_to_count(:flush), do: 5
  defp rank_to_count(:full_house), do: 6
  defp rank_to_count(:four_of_a_kind), do: 5
  defp rank_to_count(:straight_flush), do: 5
  defp rank_to_count(:royal_flush), do: 5

  defp rank_to_value("2"), do: 2
  defp rank_to_value("3"), do: 3
  defp rank_to_value("4"), do: 4
  defp rank_to_value("5"), do: 5
  defp rank_to_value("6"), do: 6
  defp rank_to_value("7"), do: 7
  defp rank_to_value("8"), do: 8
  defp rank_to_value("9"), do: 9
  defp rank_to_value("10"), do: 10
  defp rank_to_value("J"), do: 11
  defp rank_to_value("Q"), do: 12
  defp rank_to_value("K"), do: 13
  defp rank_to_value("A"), do: 14
end