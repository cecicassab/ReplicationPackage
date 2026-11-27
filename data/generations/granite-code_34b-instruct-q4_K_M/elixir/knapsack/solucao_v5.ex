defmodule Knapsack do
  @doc """
  Return the maximum value that a knapsack can carry.
  """
  @spec maximum_value(items :: [%{value: integer, weight: integer}], maximum_weight :: integer) ::
          integer
  def maximum_value(items, maximum_weight) do
    items
    |> Enum.sort_by(fn %{value: value, weight: weight} -> value / weight end, :desc)
    |> Enum.reduce_while(0, fn %{value: value, weight: weight}, acc ->
      if weight <= maximum_weight do
        maximum_weight = maximum_weight - weight
        {:cont, acc + value}
      else
        {:halt, acc}
      end
    end)
  end
end