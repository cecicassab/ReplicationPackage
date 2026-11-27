defmodule Knapsack do
  @doc """
  Return the maximum value that a knapsack can carry.
  """
  @spec maximum_value(items :: [%{value: integer, weight: integer}], maximum_weight :: integer) ::
          integer
  def maximum_value(items, maximum_weight) do
    items
    |> Enum.sort_by(fn %{weight: weight, value: value} ->
      value / weight
    end)
    |> Enum.reduce_while(0, fn %{value: value, weight: weight}, acc ->
      if acc + weight <= maximum_weight do
        {:cont, acc + value}
      else
        {:halt, acc}
      end
    end)
  end
end