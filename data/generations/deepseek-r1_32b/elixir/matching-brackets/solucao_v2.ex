defmodule MatchingBrackets do
  @doc """
  Checks that all the brackets and braces in the string are matched correctly, and nested correctly
  """
  @spec check_brackets(String.t()) :: boolean
  def check_brackets(str) do
    filtered = String.graphemes(str) 
              |> Enum.filter(fn c -> c in ['(', ')', '{', '}', '[', ']'] end)
    result = Enum.reduce(filtered, [], fn c, acc ->
      if c in ['(', '{', '['] do
        [c | acc]
      else
        if acc == [] do
          :error
        else
          top = List.first(acc)
          rest = List.rest(acc)
          if Map.get(%{')' => '(', '}' => '{', ']' => '['}, c) == top do
            rest
          else
            :error
          end
        end
      end
    end)
    if result == :error do
      false
    else
      result == []
    end
  end
end