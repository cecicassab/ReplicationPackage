defmodule MatchingBrackets do
  @doc """
  Checks that all the brackets and braces in the string are matched correctly, and nested correctly
  """
  @spec check_brackets(String.t()) :: boolean
  def check_brackets(str) do
    str
    |> String.graphemes()
    |> Enum.reduce_while({[], %{"(" => ")", "[" => "]", "{" => "}"}}, fn char, {stack, map} ->
      case char do
        "(" <|> "[" <|> "{" -> {:cont, {[char | stack], map}}
        ")" <|> "]" <|> "}" ->
          case stack do
            [head | tail] when map[head] == char -> {:cont, {tail, map}}
            _ -> {:halt, false}
          end
        _ -> {:cont, {stack, map}}
      end
    end)
    |> case do
      {[], _} -> true
      _ -> false
    end
  end
end