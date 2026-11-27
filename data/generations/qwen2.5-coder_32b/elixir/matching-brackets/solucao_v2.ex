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
      "[", stack -> ["[" | stack]
      "{", stack -> ["{" | stack]
      ")", [head | tail] -> if head == "(", do: tail, else: :error
      ")", _ -> :error
      "]", [head | tail] -> if head == "[", do: tail, else: :error
      "]", _ -> :error
      "}", [head | tail] -> if head == "{", do: tail, else: :error
      "}", _ -> :error
      _, stack -> stack
    end)
    |> case do
      [] -> true
      _ -> false
    end
  end
end