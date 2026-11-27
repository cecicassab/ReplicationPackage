defmodule Poker do
  @doc """
  Given a list of poker hands, return a list containing the highest scoring hand.

  If two or more hands tie, return the list of tied hands in the order they were received.
  """
  @spec best_hand(list(list(String.t()))) :: list(list(String.t()))
  def best_hand(hands) do
    hands
    |> Enum.map(&{hand_rank/1, &1})
    |> Enum.max_by(fn {rank, _} -> rank end)
    |> case do
      {_, best_hand} -> Enum.filter(hands, &(&1 == best_hand))
    end
  end

  defp hand_rank(hand) do
    {ranks, suits} = Enum.unzip(Enum.map(hand, fn card -> parse_card(card) end))
    rank_counts = Enum.frequencies(ranks)
    sorted_ranks = Enum.sort(ranks, &(&1 > &2))
    is_flush = Enum.uniq(suits) == [hd(suits)]
    is_straight = straight?(sorted_ranks)

    cond do
      is_flush and is_straight -> {:straight_flush, sorted_ranks}
      max_value(rank_counts) == 4 -> {:four_of_a_kind, sorted_ranks}
      {3, 2} in Enum.frequencies(rank_counts) -> {:full_house, sorted_ranks}
      is_flush -> {:flush, sorted_ranks}
      is_straight -> {:straight, sorted_ranks}
      max_value(rank_counts) == 3 -> {:three_of_a_kind, sorted_ranks}
      Enum.count(rank_counts, fn {_, v} -> v == 2 end) == 2 -> {:two_pair, sorted_ranks}
      max_value(rank_counts) == 2 -> {:one_pair, sorted_ranks}
      true -> {:high_card, sorted_ranks}
    end
  end

  defp parse_card(card) do
    {rank, suit} = String.split_at(card, -1)
    {rank_value(rank), suit}
  end

  defp rank_value(rank) do
    case rank do
      "A" -> 14
      "K" -> 13
      "Q" -> 12
      "J" -> 11
      "10" -> 10
      _ -> String.to_integer(rank)
    end
  end

  defp straight?(ranks) do
    Enum.chunk_every(ranks, 2, 1, :discard)
    |> Enum.all?(fn [a, b] -> a == b + 1 end)
  end

  defp max_value(counts) do
    Enum.max_by(counts, fn {_, v} -> v end) |> elem(1)
  end
end