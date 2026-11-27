defmodule CollatzConjecture do
  @doc """
  calc/1 takes an integer and returns the number of steps required to get the
  number to 1 when following the rules:
    - if number is odd, multiply with 3 and add 1
    - if number is even, divide by 2
  """
  @spec calc(input :: pos_integer()) :: non_neg_integer()
  def calc(input) do
    steps(input, 0)
  end

  defp steps(1, count), do: count
  defp steps(input, count) when rem(input, 2) == 0, do: steps(div(input, 2), count + 1)
  defp steps(input, count), do: steps(input * 3 + 1, count + 1)
end