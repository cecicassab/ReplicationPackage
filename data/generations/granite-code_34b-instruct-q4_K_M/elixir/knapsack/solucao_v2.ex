defmodule Knapsack do
  @doc """
  Return the maximum value that a knapsack can carry.
  """
  @spec maximum_value(items :: [%{value: integer, weight: integer}], maximum_weight :: integer) ::
          integer
  def maximum_value(items, maximum_weight) do
    items
    |> Enum.sort_by(& &1.value/(&1.weight), :desc)
    |> Enum.reduce(0, fn item, acc ->
      if acc + item.weight <= maximum_weight,
        do: acc + item.value,
        else: acc
    end)
  end
end