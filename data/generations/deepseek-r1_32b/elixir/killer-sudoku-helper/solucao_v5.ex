defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    exclude = cage[:exclude]
    size = cage[:size]
    sum = cage[:sum]

    pool = Enum.to_list(1..9) -- exclude
    all_combinations = Enum.combination(pool, size)
    Enum.filter(all_combinations, fn combo -> Enum.sum(combo) == sum end)
  end
end