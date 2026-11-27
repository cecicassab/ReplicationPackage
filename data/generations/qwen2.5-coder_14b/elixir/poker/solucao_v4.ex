defmodule Poker do
  @doc """
  Given a list of poker hands, return a list containing the highest scoring hand.

  If two or more hands tie, return the list of tied hands in the order they were received.
  """
  @spec best_hand(list(list(String.t()))) :: list(list(String.t()))
  def best_hand(hands) do
    hands
    |> Enum.map(&rank_hand/1)
    |> Enum.max_by(&elem(&1, 0))
    |> elem(1)
  end

  defp rank_hand(hand) do
    ranks = hand |> Enum.map(&String.first/1) |> Enum.sort_by(&rank_value/1)
    suits = hand |> Enum.map(&String.last/1)

    cond do
      is_flush?(suits) and is_straight?(ranks) -> {9, ranks}
      is_four_of_a_kind?(ranks) -> {8, ranks}
      is_full_house?(ranks) -> {7, ranks}
      is_flush?(suits) -> {6, ranks}
      is_straight?(ranks) -> {5, ranks}
      is_three_of_a_kind?(ranks) -> {4, ranks}
      is_two_pair?(ranks) -> {3, ranks}
      is_one_pair?(ranks) -> {2, ranks}
      true -> {1, ranks}
    end
  end

  defp is_flush?(suits), do: suits |> Enum.uniq() |> length() == 1

  defp is_straight?(ranks) do
    values = ranks |> Enum.map(&rank_value/1)
    Enum.all?(0..3, fn i -> Enum.member?(values, Enum.at(values, i) + 1) end)
  end

  defp is_four_of_a_kind?(ranks), do: count_ranks(ranks) |> Enum.any?(&match?({4, _}))

  defp is_full_house?(ranks), do: count_ranks(ranks) |> Enum.sort() == [{2, _}, {3, _}]

  defp is_three_of_a_kind?(ranks), do: count_ranks(ranks) |> Enum.any?(&match?({3, _}))

  defp is_two_pair?(ranks), do: count_ranks(ranks) |> Enum.filter(&match?({2, _})) |> length() == 2

  defp is_one_pair?(ranks), do: count_ranks(ranks) |> Enum.any?(&match?({2, _}))

  defp count_ranks(ranks), do: ranks |> Enum.frequencies() |> Enum.sort_by({&1, &2}, {:desc, :desc})

  defp rank_value(rank) do
    case rank do
      "A" -> 14
      "K" -> 13
      "Q" -> 12
      "J" -> 11
      "T" -> 10
      rank -> String.to_integer(rank)
    end
  end
end