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
      
      new_dp = dp
      
      Enum.each((weight..maximum_weight).reverse, fn w ->
        possible_value = dp[w - weight] + value
        if possible_value > new_dp[w] do
          new_dp = List.replace_at(new_dp, w, possible_value)
        end
      end)
      
      dp = new_dp
    end)
    
    Enum.max(dp)
  end
end