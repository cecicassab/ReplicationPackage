defmodule MatchingBrackets do
  @doc """
  Checks that all the brackets and braces in the string are matched correctly, and nested correctly
  """
  @spec check_brackets(String.t()) :: boolean
  def check_brackets(str) do
    stack = []
    closing_map = %{
      ')' => '(', 
      '}' => '{', 
      ']' => '['
    }
    for char <- str do
      if char in ['(', '{', '['] do
        stack = [char | stack]
      else if Map.has_key?(closing_map, char) do
        if stack == [] do
          return false
        end
        expected = closing_map[char]
        actual = List.first(stack)
        if actual != expected do
          return false
        end
        stack = List.rest(stack)
      end
      end
    end
    stack == []
  end
end