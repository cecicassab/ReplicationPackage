defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    1..9
    |> Enum.filter(&(&1 not in cage.exclude))
    |> Enum.combinations(cage.size)
    |> Enum.filter(&Enum.sum(&1) == cage.sum)
    |> Enum.sort()
  end
end