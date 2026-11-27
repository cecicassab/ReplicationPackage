defmodule Knapsack do
  @doc """
  Return the maximum value that a knapsack can carry.
  """
  @spec maximum_value(items :: [%{value: integer, weight: integer}], maximum_weight :: integer) ::
          integer
  def maximum_value(items, maximum_weight) do
    do_maximum_value(items, maximum_weight, 0)
  end

  defp do_maximum_value(_items, 0, total_value), do: total_value
  defp do_maximum_value([], _maximum_weight, total_value), do: total_value

  defp do_maximum_value([item | rest], maximum_weight, total_value) do
    %{value: value, weight: weight} = item

    if weight > maximum_weight do
      do_maximum_value(rest, maximum_weight, total_value)
    else
      do_maximum_value(rest, maximum_weight - weight, total_value + value)
    end
  end
end