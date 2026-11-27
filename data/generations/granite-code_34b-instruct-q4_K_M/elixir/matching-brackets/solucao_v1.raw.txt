defmodule MatchingBrackets do
  @doc """
  Checks that all the brackets and braces in the string are matched correctly, and nested correctly
  """
  @spec check_brackets(String.t()) :: boolean
  def check_brackets(str) do
    stack = []
    for char <- str do
      if char in ["[", "{", "("] do
        stack = [char | stack]
      else
        if stack == [] do
          return false
        else
          top = List.first(stack)
          if (char == "]" && top != "[") || (char == "}" && top != "{") || (char == ")" && top != "(") do
            return false
          else
            stack = List.delete_at(stack, 0)
          end
        end
      end
    end
    stack == []
  end
end