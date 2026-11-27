defmodule Poker do
  @doc """
  Given a list of poker hands, return a list containing the highest scoring hand.

  If two or more hands tie, return the list of tied hands in the order they were received.
  """
  @spec best_hand(list(list(String.t()))) :: list(list(String.t()))
  def best_hand(hands) do
    hands
    |> Enum.map(&{hand_rank(&1), &1})
    |> Enum.sort(&compare_hands/2)
    |> Enum.filter(fn {rank, _} -> rank == elem(hd(&1), 0) end)
    |> Enum.map(&elem(&1, 1))
  end

  defp hand_rank(hand) do
    {ranks, suits} = Enum.unzip(Enum.map(hand, &parse_card/1))
    rank_counts = Enum.frequencies(ranks)
    sorted_ranks = Enum.sort(ranks, &(&1 > &2))
    is_flush = Enum.uniq(suits) == [hd(suits)]
    is_straight = straight?(sorted_ranks)

    cond do
      is_flush and is_straight -> {:straight_flush, sorted_ranks}
      max_value(rank_counts) == 4 -> {:four_of_a_kind, key_of_max_value(rank_counts), sorted_ranks -- [key_of_max_value(rank_counts)]}
      sorted_ranks == [a, a, a, b, b] or sorted_ranks == [b, b, a, a, a] -> {:full_house, key_of_max_value(rank_counts), key_of_min_value(rank_counts)}
      is_flush -> {:flush, sorted_ranks}
      is_straight -> {:straight, sorted_ranks}
      max_value(rank_counts) == 3 -> {:three_of_a_kind, key_of_max_value(rank_counts), sorted_ranks -- List.duplicate(key_of_max_value(rank_counts), 3)}
      sorted_ranks == [a, a, b, b, c] or sorted_ranks == [a, b, b, c, c] or sorted_ranks == [a, b, c, c, c] -> {:two_pair, Enum.sort([key_of_max_value(rank_counts), key_of_min_value(rank_counts)], &(&1 > &2)), sorted_ranks -- List.duplicate(key_of_max_value(rank_counts), 2) -- List.duplicate(key_of_min_value(rank_counts), 2)}
      max_value(rank_counts) == 2 -> {:one_pair, key_of_max_value(rank_counts), sorted_ranks -- List.duplicate(key_of_max_value(rank_counts), 2)}
      true -> {:high_card, sorted_ranks}
    end
  end

  defp parse_card(card) do
    {rank, suit} = String.split_at(card, -1)
    {rank_value(rank), suit}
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

  defp straight?(ranks) do
    Enum.chunk_every(ranks, 2, 1, :discard)
    |> Enum.all?(fn [a, b] -> a == b + 1 end)
  end

  defp max_value(map) do
    map
    |> Enum.map(&elem(&1, 1))
    |> Enum.max()
  end

  defp key_of_max_value(map) do
    map
    |> Enum.max_by(&elem(&1, 1))
    |> elem(0)
  end

  defp key_of_min_value(map) do
    map
    |> Enum.min_by(&elem(&1, 1))
    |> elem(0)
  end

  defp compare_hands({rank1, _}, {rank2, _}) do
    rank1 >= rank2
  end
end