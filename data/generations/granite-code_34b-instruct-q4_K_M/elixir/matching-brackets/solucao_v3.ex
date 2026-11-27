defmodule MatchingBrackets do
  @doc """
  Checks that all the brackets and braces in the string are matched correctly, and nested correctly
  """
  @spec check_brackets(String.t()) :: boolean
  def check_brackets(str) do
    stack = []
    for char <- str do
      case char do
        "(" -> stack = [char | stack]
        "{" -> stack = [char | stack]
        "[" -> stack = [char | stack]
        ")" -> if stack == [] || hd(stack) != "(" do return false end; stack = tl(stack)
        "}" -> if stack == [] || hd(stack) != "{" do return false end; stack = tl(stack)
        "]" -> if stack == [] || hd(stack) != "[" do return false end; stack = tl(stack)
        _ -> next
      end
    end
    if stack == [] do
      true
    else
      false
    end
  end
end