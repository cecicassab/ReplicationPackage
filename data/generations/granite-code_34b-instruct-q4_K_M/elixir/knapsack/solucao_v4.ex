defmodule Knapsack do
  @doc """
  Return the maximum value that a knapsack can carry.
  """
  @spec maximum_value(items :: [%{value: integer, weight: integer}], maximum_weight :: integer) ::
          integer
  def maximum_value(items, maximum_weight) do
    do_maximum_value(items, maximum_weight, 0, 0, %{})
  end

  defp do_maximum_value([], _, total_weight, total_value, _cache) do
    total_value
  end

  defp do_maximum_value(
         [%{value: value, weight: weight} = item | items],
         maximum_weight,
         total_weight,
         total_value,
         cache
       ) do
    with key when key not in Map.keys(cache) <- {total_weight + weight, total_value + value},
         do: cache = Map.put(cache, key, do_maximum_value(items, maximum_weight, key, cache))

    if total_weight + weight <= maximum_weight do
      max(total_value + value, cache[{total_weight + weight, total_value + value}])
    else
      cache[{total_weight, total_value}]
    end
  end
end