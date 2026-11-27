defmodule CollatzConjecture do
  @doc """
  calc/1 takes an integer and returns the number of steps required to get the
  number to 1 when following the rules:
    - if number is odd, multiply with 3 and add 1
    - if number is even, divide by 2
  """
  @spec calc(input :: pos_integer()) :: non_neg_integer()
  def calc(1) do
    0
  end

  def calc(n) do
    if rem(n, 2) == 0 do
      next_n = n / 2
    else
      next_n = 3 * n + 1
    end
    1 + calc(next_n)
  end
end