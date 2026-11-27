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
    |> then(fn {_, hand} -> [hand] end)
  end

  defp hand_rank(hand) do
    {ranks, suits} = hand |> Enum.map(&String.split_at(&1, -1)) |> Enum.unzip()
    rank_values = ranks |> Enum.map(&rank_value/1) |> Enum.sort()

    cond do
      royal_flush?(rank_values, suits) -> {10, rank_values}
      straight_flush?(rank_values, suits) -> {9, rank_values}
      four_of_a_kind?(rank_values) -> {8, four_of_a_kind_values(rank_values)}
      full_house?(rank_values) -> {7, full_house_values(rank_values)}
      flush?(suits) -> {6, rank_values}
      straight?(rank_values) -> {5, rank_values}
      three_of_a_kind?(rank_values) -> {4, three_of_a_kind_values(rank_values)}
      two_pairs?(rank_values) -> {3, two_pairs_values(rank_values)}
      one_pair?(rank_values) -> {2, one_pair_values(rank_values)}
      true -> {1, rank_values}
    end
  end

  defp rank_value(rank) do
    case rank do
      "2" -> 2
      "3" -> 3
      "4" -> 4
      "5" -> 5
      "6" -> 6
      "7" -> 7
      "8" -> 8
      "9" -> 9
      "10" -> 10
      "J" -> 11
      "Q" -> 12
      "K" -> 13
      "A" -> 14
    end
  end

  defp royal_flush?(rank_values, suits) do
    straight_flush?(rank_values, suits) && Enum.max(rank_values) == 14
  end

  defp straight_flush?(rank_values, suits) do
    straight?(rank_values) && flush?(suits)
  end

  defp four_of_a_kind?(rank_values) do
    Enum.any?(Enum.frequencies(rank_values), fn {_rank, count} -> count == 4 end)
  end

  defp four_of_a_kind_values(rank_values) do
    {rank, _} = Enum.find(Enum.frequencies(rank_values), fn {_rank, count} -> count == 4 end)
    [rank, Enum.find(rank_values, &(&1 != rank))]
  end

  defp full_house?(rank_values) do
    three_of_a_kind?(rank_values) && one_pair?(rank_values)
  end

  defp full_house_values(rank_values) do
    {three_rank, _} = Enum.find(Enum.frequencies(rank_values), fn {_rank, count} -> count == 3 end)
    {pair_rank, _} = Enum.find(Enum.frequencies(rank_values), fn {_rank, count} -> count == 2 end)
    [three_rank, pair_rank]
  end

  defp flush?(suits) do
    Enum.uniq(suits) |> length() == 1
  end

  defp straight?(rank_values) do
    Enum.chunk_every(Enum.uniq(rank_values), 2, 1, :discard)
    |> Enum.all?(fn [a, b] -> b - a == 1 end)
  end

  defp three_of_a_kind?(rank_values) do
    Enum.any?(Enum.frequencies(rank_values), fn {_rank, count} -> count == 3 end)
  end

  defp three_of_a_kind_values(rank_values) do
    {rank, _} = Enum.find(Enum.frequencies(rank_values), fn {_rank, count} -> count == 3 end)
    Enum.filter(rank_values, &(&1 != rank))
    |> Enum.sort()
    |> Enum.reverse()
    |> Kernel.++([rank])
  end

  defp two_pairs?(rank_values) do
    Enum.frequencies(rank_values)
    |> Enum.filter(fn {_rank, count} -> count == 2 end)
    |> length() == 2
  end

  defp two_pairs_values(rank_values) do
    pairs = Enum.frequencies(rank_values) |> Enum.filter(fn {_rank, count} -> count == 2 end)
    pair_ranks = Enum.map(pairs, &elem(&1, 0)) |> Enum.sort() |> Enum.reverse()
    other_rank = Enum.find(rank_values, &(&1 not in pair_ranks))
    pair_ranks ++ [other_rank]
  end

  defp one_pair?(rank_values) do
    Enum.any?(Enum.frequencies(rank_values), fn {_rank, count} -> count == 2 end)
  end

  defp one_pair_values(rank_values) do
    {rank, _} = Enum.find(Enum.frequencies(rank_values), fn {_rank, count} -> count == 2 end)
    Enum.filter(rank_values, &(&1 != rank))
    |> Enum.sort()
    |> Enum.reverse()
    |> Kernel.++([rank, rank])
  end
end