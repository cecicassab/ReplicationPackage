defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    allowed = (1..9) -- cage[:exclude]
    all_combinations = Enum.combination(allowed, cage[:size])
    valid_combinations = Enum.filter(all_combinations, fn combo -> Enum.sum(combo) == cage[:sum] end)
    valid_combinations
  end
end