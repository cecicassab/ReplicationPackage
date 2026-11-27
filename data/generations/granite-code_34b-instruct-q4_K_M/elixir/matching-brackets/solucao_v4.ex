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
        if is_nil(stack) or char != matching_bracket(hd(stack)) do
          return false
        else
          stack = tl(stack)
        end
      end
    end
    if stack == [] do
      true
    else
      false
    end
  end

  defp matching_bracket("["), do: "]"
  defp matching_bracket("{"), do: "}"
  defp matching_bracket("("), do: ")"
end