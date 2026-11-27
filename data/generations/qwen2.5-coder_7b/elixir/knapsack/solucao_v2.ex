defmodule Knapsack do
  @doc """
  Return the maximum value that a knapsack can carry.
  """
  @spec maximum_value(items :: [%{value: integer, weight: integer}], maximum_weight :: integer) ::
          integer
  def maximum_value(items, maximum_weight) do
    items
    |> Enum.reduce_while(0, fn item, acc ->
      if item.weight <= maximum_weight do
        new_max_weight = maximum_weight - item.weight
        new_value = acc + item.value
        {:cont, new_value}
      else
        {:halt, acc}
      end
    end)
  end
end