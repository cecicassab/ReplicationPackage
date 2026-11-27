defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    exclude = cage[:exclude]
    size = cage[:size]
    sum = cage[:sum]
    available = (1..9) |> Enum.to_list() |> Enum.reject(fn x -> Enum.member?(exclude, x) end)
    all_combinations = Enum.combination(available, size)
    valid_combinations = Enum.filter(all_combinations, fn combo -> Enum.sum(combo) == sum end)
    valid_combinations
  end
end