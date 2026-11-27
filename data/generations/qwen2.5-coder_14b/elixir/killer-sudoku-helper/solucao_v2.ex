defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    1..9
    |> Enum.filter(&(&1 not in cage.exclude))
    |> combinations(cage.size, cage.sum, [])
    |> Enum.sort()
  end

  defp combinations(_, 0, 0, acc), do: [Enum.reverse(acc)]

  defp combinations([], _, _, _), do: []

  defp combinations([h | t], size, sum, acc) when h > sum, do: combinations(t, size, sum, acc)

  defp combinations([h | t], size, sum, acc) do
    combinations(t, size - 1, sum - h, [h | acc]) ++ combinations(t, size, sum, acc)
  end
end