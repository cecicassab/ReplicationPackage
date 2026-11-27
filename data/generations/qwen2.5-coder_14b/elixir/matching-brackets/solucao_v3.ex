defmodule MatchingBrackets do
  @doc """
  Checks that all the brackets and braces in the string are matched correctly, and nested correctly
  """
  @spec check_brackets(String.t()) :: boolean
  def check_brackets(str) do
    str
    |> String.graphemes()
    |> Enum.reduce([], fn char, acc ->
      case char do
        "[" -> ["[" | acc]
        "]" -> if acc == [] or hd(acc) != "[", do: throw(:unmatched), else: tl(acc)
        "{" -> ["{" | acc]
        "}" -> if acc == [] or hd(acc) != "{", do: throw(:unmatched), else: tl(acc)
        "(" -> ["(" | acc]
        ")" -> if acc == [] or hd(acc) != "(", do: throw(:unmatched), else: tl(acc)
        _ -> acc
      end
    end)
    |> case do
      [] -> true
      _ -> false
    end
  rescue
    :unmatched -> false
  end
end