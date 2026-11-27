defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    cage
    |> Map.take([:exclude, :size, :sum])
    |> Map.put(:exclude, MapSet.new(cage.exclude))
    |> generate_combinations()
    |> Enum.sort()
  end

  defp generate_combinations(%{exclude: exclude, size: size, sum: sum}) do
    generate_combinations(exclude, size, sum, 1, [])
  end

  defp generate_combinations(_exclude, size, _sum, _current, acc) when size < 0, do: acc

  defp generate_combinations(exclude, size, sum, current, acc) when current > 9, do: acc

  defp generate_combinations(exclude, size, sum, current, acc) do
    if MapSet.member?(exclude, current) do
      generate_combinations(exclude, size, sum, current + 1, acc)
    else
      generate_combinations(exclude, size - 1, sum - current, current + 1, [acc ++ [current]])
    end
  end
end