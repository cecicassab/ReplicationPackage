defmodule MatchingBrackets do
  @doc """
  Checks that all the brackets and braces in the string are matched correctly, and nested correctly
  """
  @spec check_brackets(String.t()) :: boolean
  def check_brackets(str) do
    str
    |> String.graphemes()
    |> Enum.reduce([], fn
      "(", stack -> ["(" | stack]
      ")", ["(" | stack] -> stack
      ")", _ -> false
      "{", stack -> ["{" | stack]
      "}", ["{" | stack] -> stack
      "}", _ -> false
      "[", stack -> ["[" | stack]
      "]", ["[" | stack] -> stack
      "]", _ -> false
      _, stack -> stack
    end)
    |> case do
      [] -> true
      _ -> false
    end
  end
end