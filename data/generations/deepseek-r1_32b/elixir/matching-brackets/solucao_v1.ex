defmodule MatchingBrackets do
  @doc """
  Checks that all the brackets and braces in the string are matched correctly, and nested correctly
  """
  @spec check_brackets(String.t()) :: boolean
  def check_brackets(str) do
    closing_map = %{
      ')' => '(', 
      '}' => '{', 
      ']' => '['
    }
    
    filtered = String.graphemes(str) |> Enum.filter(fn c -> c in ['(', ')', '{', '}', '[', ']'] end)
    
    stack = Enum.reduce(filtered, [], fn c, stack ->
      if c in ['(', '{', '['] do
        [c | stack]
      else
        if stack == [] do
          nil
        else
          expected = Map.get(closing_map, c)
          top = List.first(stack)
          if top == expected do
            List.rest(stack)
          else
            nil
          end
        end
      end
    end)
    
    stack != nil and stack == []
  end
end