defmodule Poker do
  @doc """
  Given a list of poker hands, return a list containing the highest scoring hand.

  If two or more hands tie, return the list of tied hands in the order they were received.
  """
  @spec best_hand(list(list(String.t()))) :: list(list(String.t()))
  def best_hand(hands) do
    hands
    |> Enum.map(&{hand_rank/1, &1})
    |> Enum.max_by(&elem(&1, 0), fn {rank1, _}, {rank2, _} -> rank1 >= rank2 end)
    |> then(fn {_, hand} -> [hand] end)
  end

  defp hand_rank(hand) do
    {ranks, suits} = hand |> Enum.map(&String.split_at/1) |> Enum.unzip()
    ranks = ranks |> Enum.map(&rank_value/1) |> Enum.sort()

    straight? = straight?(ranks)
    flush? = flush?(suits)
    counts = ranks |> Enum.frequencies() |> Map.values() |> Enum.sort()

    cond do
      flush? and straight? and ranks == [10, 11, 12, 13, 14] -> {:royal_flush, ranks}
      flush? and straight? -> {:straight_flush, ranks}
      counts == [5] -> {:five_of_a_kind, ranks}
      counts == [4, 1] -> {:four_of_a_kind, ranks}
      counts == [3, 2] -> {:full_house, ranks}
      flush? -> {:flush, ranks}
      straight? -> {:straight, ranks}
      counts == [3, 1, 1] -> {:three_of_a_kind, ranks}
      counts == [2, 2, 1] -> {:two_pair, ranks}
      counts == [2, 1, 1, 1] -> {:one_pair, ranks}
      true -> {:high_card, ranks}
    end
  end

  defp rank_value("A"), do: 14
  defp rank_value("K"), do: 13
  defp rank_value("Q"), do: 12
  defp rank_value("J"), do: 11
  defp rank_value("10"), do: 10
  defp rank_value(rank), do: String.to_integer(rank)

  defp straight?(ranks) when ranks == [2, 3, 4, 5, 14], do: true
  defp straight?(ranks), do: Enum.chunk_every(ranks, 2, 1, :discard) |> Enum.all?(fn [a, b] -> b == a + 1 end)

  defp flush?(suits), do: Enum.uniq(suits) |> length() == 1
end