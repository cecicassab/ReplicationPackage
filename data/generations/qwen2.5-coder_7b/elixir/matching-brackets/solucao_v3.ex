defmodule MatchingBrackets do
  @doc """
  Checks that all the brackets and braces in the string are matched correctly, and nested correctly
  """
  @spec check_brackets(String.t()) :: boolean
  def check_brackets(str) do
    str
    |> String.graphemes()
    |> Enum.reduce_while({[], :open}, fn char, {stack, state} ->
      case {char, state} do
        {"[", :open} -> {:cont, {[char | stack], :open}}
        {"{", :open} -> {:cont, {[char | stack], :open}}
        {"(", :open} -> {:cont, {[char | stack], :open}}
        {"]", :open} -> 
          case stack do
            [ "[" | rest ] -> {:cont, {rest, :open}}
            _ -> {:halt, false}
          end
        {"}", :open} -> 
          case stack do
            [ "{" | rest ] -> {:cont, {rest, :open}}
            _ -> {:halt, false}
          end
        {")", :open} -> 
          case stack do
            [ "(" | rest ] -> {:cont, {rest, :open}}
            _ -> {:halt, false}
          end
        _ -> {:cont, {stack, state}}
      end
    end)
    |> case do
      {[], :open} -> true
      _ -> false
    end
  end
end