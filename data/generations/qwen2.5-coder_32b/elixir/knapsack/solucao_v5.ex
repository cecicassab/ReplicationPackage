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
    |> Enum.reduce(items, fn _, acc ->
      Enum.reduce(items, acc, fn %{weight: weight, value: value}, acc ->
        Enum.reduce(0..maximum_weight, acc, fn w, acc ->
          if w < weight do
            acc
          else
            max_value = max(acc[w], acc[w - weight] + value)
            Map.put(acc, w, max_value)
          end
        end)
      end)
    end)
    |> Map.get(maximum_weight)
  end
end