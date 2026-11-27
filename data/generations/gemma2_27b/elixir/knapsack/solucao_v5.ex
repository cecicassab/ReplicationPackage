defmodule Knapsack do
  @doc """
  Return the maximum value that a knapsack can carry.
  """
  @spec maximum_value(items :: [%{value: integer, weight: integer}], maximum_weight :: integer) ::
          integer
  def maximum_value(items, maximum_weight) do
    Enum.reduce(items, 0, fn item, acc ->
      {value, weight} = {item.value, item.weight}
      if weight <= maximum_weight do
        max(acc, value + maximum_value(Enum.reject(items, &(&1.weight == weight)), maximum_weight - weight))
      else
        max(acc, maximum_value(Enum.reject(items, &(&1.weight == weight)), maximum_weight))
      end
    end)
  end
end