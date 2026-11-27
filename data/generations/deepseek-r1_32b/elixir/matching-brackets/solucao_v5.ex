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
      case char do
        '(' | '{' | '[' ->
          stack = [char | stack]
        c when c in Map.keys(closing_map) ->
          if stack == [] do
            return false
          end
          expected = closing_map[c]
          popped = List.first(stack)
          stack = List.rest(stack)
          if popped != expected do
            return false
          end
        _ ->
          # Ignore other characters
      end
    end

    stack == []
  end
end