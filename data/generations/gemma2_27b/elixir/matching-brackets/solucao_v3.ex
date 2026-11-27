defmodule MatchingBrackets do
  @doc """
  Checks that all the brackets and braces in the string are matched correctly, and nested correctly
  """
  @spec check_brackets(String.t()) :: boolean
  def check_brackets(str) do
    str
    |> String.graphemes()
    |> Enum.reduce({[], []}, fn char, {stack, unmatched} ->
      case char do
        "[" -> {stack ++ ["["], unmatched}
        "{" -> {stack ++ ["{"], unmatched}
        "(" -> {stack ++ ["("], unmatched}
        "]" ->
          case Enum.pop(stack) do
            {^stack, "["} -> {stack, unmatched}
            _ -> {stack, unmatched ++ ["]"}
          end
        "}" ->
          case Enum.pop(stack) do
            {^stack, "{"} -> {stack, unmatched}
            _ -> {stack, unmatched ++ ["}"]}
          end
        ")" ->
          case Enum.pop(stack) do
            {^stack, "("} -> {stack, unmatched}
            _ -> {stack, unmatched ++ [")"]}
          end
        _ -> {stack, unmatched}
      end
    end)
    |> elem(1)
    |> Enum.empty?
  end
end