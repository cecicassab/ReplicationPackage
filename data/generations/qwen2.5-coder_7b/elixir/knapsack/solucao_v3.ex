defmodule Knapsack do
  @doc """
  Return the maximum value that a knapsack can carry.
  """
  @spec maximum_value(items :: [%{value: integer, weight: integer}], maximum_weight :: integer) ::
          integer
  def maximum_value(items, maximum_weight) do
    items
    |> Enum.sort_by(& &1.value, :desc)
    |> Enum.reduce_while({0, 0, maximum_weight}, fn item, {current_value, current_weight, remaining_weight} ->
      if item.weight <= remaining_weight do
        {:cont, {current_value + item.value, current_weight + item.weight, remaining_weight - item.weight}}
      else
        {:halt, {current_value, current_weight, remaining_weight}}
      end
    end)
    |> elem(0)
  end
end