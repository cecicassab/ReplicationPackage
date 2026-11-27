defmodule Knapsack do
  @doc """
  Return the maximum value that a knapsack can carry.
  """
  @spec maximum_value(items :: [%{value: integer, weight: integer}], maximum_weight :: integer) ::
          integer
  def maximum_value(items, maximum_weight) do
    0..maximum_weight
    |> Enum.reduce(%{}, fn w, acc ->
      Map.put(acc, w, 0)
    end)
    |> Enum.reduce(items, fn _, dp ->
      Enum.reduce(items, dp, fn %{weight: weight, value: value}, dp ->
        Enum.reduce(0..maximum_weight, dp, fn w, dp ->
          if w < weight do
            dp
          else
            max_value = max(dp[w], dp[w - weight] + value)
            Map.put(dp, w, max_value)
          end
        end)
      end)
    end)
    |> Map.get(maximum_weight)
  end
end