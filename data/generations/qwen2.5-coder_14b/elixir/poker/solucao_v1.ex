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
    ranks = hand |> Enum.map(&String.first/1) |> Enum.sort(&rank_order/2)
    suits = hand |> Enum.map(&String.last/1)

    cond do
      is_flush?(suits) and is_straight?(ranks) and Enum.at(ranks, 0) == "A" -> {10, hand} # Royal Flush
      is_flush?(suits) and is_straight?(ranks) -> {9, hand} # Straight Flush
      is_of_a_kind?(ranks, 4) -> {8, hand} # Four of a Kind
      is_full_house?(ranks) -> {7, hand} # Full House
      is_flush?(suits) -> {6, hand} # Flush
      is_straight?(ranks) -> {5, hand} # Straight
      is_of_a_kind?(ranks, 3) -> {4, hand} # Three of a Kind
      is_two_pair?(ranks) -> {3, hand} # Two Pair
      is_of_a_kind?(ranks, 2) -> {2, hand} # One Pair
      true -> {1, hand} # High Card
    end
  end

  defp rank_order(rank1, rank2) do
    ranks = ["2", "3", "4", "5", "6", "7", "8", "9", "T", "J", "Q", "K", "A"]
    Enum.find_index(ranks, &(&1 == rank1)) <= Enum.find_index(ranks, &(&1 == rank2))
  end

  defp is_flush?(suits), do: suits |> Enum.uniq() |> length() == 1

  defp is_straight?(ranks) do
    ranks
    |> Enum.map(&rank_order(&1, "2"))
    |> Enum.sort()
    |> Enum.chunk_every(2, 1, :discard)
    |> Enum.all?(&(&1 == [0, 1]))
  end

  defp is_of_a_kind?(ranks, n) do
    ranks
    |> Enum.group_by(& &1)
    |> Enum.any?({_, group} -> length(group) == n)
  end

  defp is_full_house?(ranks) do
    ranks
    |> Enum.group_by(& &1)
    |> Enum.any?({_, group1} -> length(group1) == 2)
    |> Kernel.&&(
      ranks
      |> Enum.group_by(& &1)
      |> Enum.any?({_, group2} -> length(group2) == 3)
    )
  end

  defp is_two_pair?(ranks) do
    ranks
    |> Enum.group_by(& &1)
    |> Enum.filter(fn {_, group} -> length(group) == 2 end)
    |> length() == 2
  end
end