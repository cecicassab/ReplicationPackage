defmodule MatchingBrackets do
  @doc """
  Checks that all the brackets and braces in the string are matched correctly, and nested correctly
  """
  @spec check_brackets(String.t()) :: boolean
  def check_brackets(str) do
    str
    |> String.graphemes()
    |> Enum.reduce_while([], fn
      ?{, acc -> {:cont, [?} | acc]}
      ?[, acc -> {:cont, [?] | acc]}
      ?(, acc -> {:cont, [?)] | acc]}
      ?}, [head | tail] when head == ?} -> {:cont, tail}
      ?], [head | tail] when head == ?] -> {:cont, tail}
      ?), [head | tail] when head == ?) -> {:cont, tail}
      _, acc -> {:cont, acc}
    end)
    |> case do
      [] -> true
      _ -> false
    end
  end
end