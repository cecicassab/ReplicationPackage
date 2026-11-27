defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    cage
    |> Map.take([:sum, :size, :exclude])
    |> Map.put(:min, 1)
    |> Map.put(:max, 9)
    |> Map.put(:combinations, [])
    |> generate_combinations()
    |> Map.get(:combinations)
  end

  defp generate_combinations(cage) do
    cage
    |> generate_combinations(cage.min, cage.size, cage.exclude, [])
    |> Map.update!(:combinations, &Enum.reverse/1)
  end

  defp generate_combinations(cage, _, 0, _, acc) do
    Map.update!(cage, :combinations, &(&1 ++ [acc]))
  end

  defp generate_combinations(cage, current, size, exclude, acc) do
    if current in exclude do
      generate_combinations(cage, current + 1, size, exclude, acc)
    else
      cage
      |> generate_combinations(current + 1, size - 1, exclude, [current | acc])
      |> generate_combinations(current + 1, size, exclude, acc)
    end
  end

  defp generate_combinations(cage, current, size, exclude, acc) when current > cage.max do
    cage
  end
end