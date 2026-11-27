defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    1..9
    |> Enum.to_list()
    |> Enum.filter(&(&1 not in cage.exclude))
    |> combinations(cage.size, [])
    |> Enum.filter(&(Enum.sum(&1) == cage.sum))
    |> Enum.sort()
  end

  defp combinations(_, 0, acc), do: [acc]
  defp combinations([], _, _), do: []
  defp combinations([h | t], size, acc) do
    combinations(t, size - 1, [h | acc]) ++ combinations(t, size, acc)
  end
end