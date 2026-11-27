defmodule Poker do
  @doc """
  Given a list of poker hands, return a list containing the highest scoring hand.

  If two or more hands tie, return the list of tied hands in the order they were received.
  """
  @spec best_hand(list(list(String.t()))) :: list(list(String.t()))
  def best_hand(hands) do
    hands
    |> Enum.map(&hand_rank/1)
    |> Enum.max_by(&elem(&1, 0))
    |> elem(1)
  end

  defp hand_rank(hand) do
    ranks = hand |> Enum.map(&rank_value/1) |> Enum.sort(:desc)
    {rank_value(ranks), hand}
  end

  defp rank_value(cards) do
    ranks = cards |> Enum.map(&rank_value/1) |> Enum.sort(:desc)
    case ranks do
      [a, a, a, a, a] -> {8, ranks} # Five of a kind
      [a, a, a, a, _] -> {7, [a | Enum.uniq(ranks)]} # Four of a kind
      [a, a, a, b, b] -> {6, [a, b | Enum.uniq(ranks)]} # Full house
      [_, _, _, _, _] = ranks when ranks == Enum.uniq(ranks) -> {5, ranks} # Flush
      [a, a, a, b, _] -> {4, [a, b | Enum.uniq(ranks)]} # Three of a kind
      [a, a, b, b, _] -> {3, [a, b | Enum.uniq(ranks)]} # Two pair
      [a, a, _, _, _] -> {2, [a | Enum.uniq(ranks)]} # One pair
      _ -> {1, ranks} # High card
    end
  end

  defp rank_value(card) do
    case card do
      "2" -> 2
      "3" -> 3
      "4" -> 4
      "5" -> 5
      "6" -> 6
      "7" -> 7
      "8" -> 8
      "9" -> 9
      "T" -> 10
      "J" -> 11
      "Q" -> 12
      "K" -> 13
      "A" -> 14
    end
  end
end