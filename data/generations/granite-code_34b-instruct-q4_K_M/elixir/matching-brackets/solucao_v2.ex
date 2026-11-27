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
        end
        last = List.first(stack)
        if last == "(" && char != ")" || last == "{" && char != "}" || last == "[" && char != "]" do
          return false
        end
        stack = List.delete_at(stack, 0)
      end
    end
    stack == []
  end
end