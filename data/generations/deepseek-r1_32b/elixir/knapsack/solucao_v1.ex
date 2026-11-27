defmodule Knapsack do
  @doc """
  Return the maximum value that a knapsack can carry.
  """
  @spec maximum_value(items :: [%{value: integer, weight: integer}], maximum_weight :: integer) ::
          integer
  def maximum_value(items, maximum_weight) do
    dp = List.duplicate(0, maximum_weight + 1)
    
    Enum.each(items, fn item ->
      weight = item[:weight]
      value = item[:value]
      
      if weight > maximum_weight do
        # Skip this item as it's too heavy
      else
        # Iterate from maximum_weight down to item's weight
        Enum.each(Enum.reverse(weight..maximum_weight), fn w ->
          if w - weight >= 0 do
            new_value = dp[w - weight] + value
            if new_value > dp[w] do
              dp = List.replace_at(dp, w, new_value)
            end
          end
        end)
      end
    end)
    
    dp[maximum_weight]
  end
end