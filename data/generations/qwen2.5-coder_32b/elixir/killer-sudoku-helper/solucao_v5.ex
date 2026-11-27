defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    1..9
    |> Enum.filter(&(&1 not in cage.exclude))
    |> combinations(cage.size, cage.sum)
    |> Enum.sort()
  end

  defp combinations(_, 0, 0), do: [[]]
  defp combinations(_, 0, _), do: []
  defp combinations([], _, _), do: []
  defp combinations([h | t], size, sum) do
    with_combinations = combinations(t, size - 1, sum - h)
    |> Enum.map(&([h | &1]))
    without_combinations = combinations(t, size, sum)
    with_combinations ++ without_combinations
  end
end