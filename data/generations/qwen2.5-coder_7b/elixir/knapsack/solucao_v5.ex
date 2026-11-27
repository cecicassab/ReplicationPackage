defmodule Knapsack do
  @doc """
  Return the maximum value that a knapsack can carry.
  """
  @spec maximum_value(items :: [%{value: integer, weight: integer}], maximum_weight :: integer) ::
          integer
  def maximum_value(items, maximum_weight) do
    items
    |> Enum.sort_by(& &1.value / &1.weight, :desc)
    |> Enum.reduce_while({0, 0}, fn item, {current_weight, current_value} ->
      if current_weight + item.weight <= maximum_weight do
        {:cont, {current_weight + item.weight, current_value + item.value}}
      else
        {:halt, {current_weight, current_value}}
      end
    end)
    |> elem(1)
  end
end