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
    ranks = hand |> Enum.map(&String.slice(&1, 0, 1)) |> Enum.sort(&compare_ranks/2)
    suits = hand |> Enum.map(&String.slice(&1, 1, 1))

    cond do
      is_flush?(suits) and is_straight?(ranks) and Enum.member?(ranks, "A") and Enum.member?(ranks, "2") ->
        {10, hand} # Royal Flush
      is_flush?(suits) and is_straight?(ranks) ->
        {9, hand} # Straight Flush
      is_of_a_kind?(ranks, 4) ->
        {8, hand} # Four of a Kind
      is_full_house?(ranks) ->
        {7, hand} # Full House
      is_flush?(suits) ->
        {6, hand} # Flush
      is_straight?(ranks) ->
        {5, hand} # Straight
      is_of_a_kind?(ranks, 3) ->
        {4, hand} # Three of a Kind
      is_two_pair?(ranks) ->
        {3, hand} # Two Pair
      is_of_a_kind?(ranks, 2) ->
        {2, hand} # One Pair
      true ->
        {1, hand} # High Card
    end
  end

  defp is_flush?(suits), do: suits |> Enum.uniq() |> length() == 1

  defp is_straight?(ranks) do
    ranks = ranks |> Enum.map(&rank_to_value/1)
    Enum.all?(0..3, fn i -> Enum.member?(ranks, Enum.at(ranks, i) + 1) end)
  end

  defp is_of_a_kind?(ranks, n) do
    ranks
    |> Enum.frequencies()
    |> Enum.any?(fn {_, count} -> count == n end)
  end

  defp is_full_house?(ranks) do
    freqs = ranks |> Enum.frequencies()
    Enum.any?(freqs, fn {_, count} -> count == 3 end) and Enum.any?(freqs, fn {_, count} -> count == 2 end)
  end

  defp is_two_pair?(ranks) do
    freqs = ranks |> Enum.frequencies()
    Enum.filter(freqs, fn {_, count} -> count == 2 end) |> length() == 2
  end

  defp compare_ranks(rank1, rank2) do
    value1 = rank_to_value(rank1)
    value2 = rank_to_value(rank2)
    value1 <= value2
  end

  defp rank_to_value(rank) do
    case rank do
      "A" -> 14
      "K" -> 13
      "Q" -> 12
      "J" -> 11
      "T" -> 10
      _ -> String.to_integer(rank)
    end
  end
end