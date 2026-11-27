defmodule Poker do
  @doc """
  Given a list of poker hands, return a list containing the highest scoring hand.

  If two or more hands tie, return the list of tied hands in the order they were received.
  """
  @spec best_hand(list(list(String.t()))) :: list(list(String.t()))
  def best_hand(hands) do
    hands
    |> Enum.map(&{hand_rank(&1), &1})
    |> Enum.max_by(&elem(&1, 0), fn {rank1, _}, {rank2, _} -> rank1 >= rank2 end)
    |> case do
      {_, hand} -> hands |> Enum.filter(&(&1 == hand))
    end
  end

  defp hand_rank(hand) do
    {ranks, suits} = hand |> Enum.map(&String.slice(&1, 0, -1)) |> Enum.split_with(&String.match?(&1, ~r/\d/))
    ranks = ranks |> Enum.map(&rank_value/1) |> Enum.sort()
    suits = Enum.uniq(suits)

    cond do
      length(suits) == 1 and straight?(ranks) -> {:straight_flush, ranks}
      four_of_a_kind?(ranks) -> {:four_of_a_kind, ranks}
      full_house?(ranks) -> {:full_house, ranks}
      length(suits) == 1 -> {:flush, ranks}
      straight?(ranks) -> {:straight, ranks}
      three_of_a_kind?(ranks) -> {:three_of_a_kind, ranks}
      two_pair?(ranks) -> {:two_pair, ranks}
      one_pair?(ranks) -> {:one_pair, ranks}
      true -> {:high_card, ranks}
    end
  end

  defp rank_value("A"), do: 14
  defp rank_value("K"), do: 13
  defp rank_value("Q"), do: 12
  defp rank_value("J"), do: 11
  defp rank_value("10"), do: 10
  defp rank_value(rank), do: String.to_integer(rank)

  defp straight?(ranks) do
    Enum.chunk_every(ranks, 2, 1, :discard) |> Enum.all?(fn [a, b] -> b == a + 1 end) or
    ranks == [2, 3, 4, 5, 14]
  end

  defp four_of_a_kind?(ranks) do
    ranks |> Enum.frequencies() |> Enum.any?(fn {_, count} -> count == 4 end)
  end

  defp full_house?(ranks) do
    ranks |> Enum.frequencies() |> Map.values() |> Enum.sort() == [2, 3]
  end

  defp three_of_a_kind?(ranks) do
    ranks |> Enum.frequencies() |> Enum.any?(fn {_, count} -> count == 3 end)
  end

  defp two_pair?(ranks) do
    ranks |> Enum.frequencies() |> Map.values() |> Enum.sort() == [1, 2, 2]
  end

  defp one_pair?(ranks) do
    ranks |> Enum.frequencies() |> Enum.any?(fn {_, count} -> count == 2 end)
  end
end