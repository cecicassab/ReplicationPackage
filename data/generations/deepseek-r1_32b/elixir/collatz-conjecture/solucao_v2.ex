defmodule CollatzConjecture do
  @doc """
  calc/1 takes an integer and returns the number of steps required to get the
  number to 1 when following the rules:
    - if number is odd, multiply with 3 and add 1
    - if number is even, divide by 2
  """
  @spec calc(input :: pos_integer()) :: non_neg_integer()
  def calc(input) do
    steps = 0
    current = input
    while current != 1 do
      if rem(current, 2) == 0 do
        current = current / 2
      else
        current = 3 * current + 1
      end
      steps += 1
    end
    steps
  end
end