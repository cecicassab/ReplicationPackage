defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    cage
    |> Map.take([:size, :sum])
    |> Map.put(:exclude, cage.exclude || [])
    |> generate_combinations()
    |> Enum.filter(&valid_combination?(&1, cage.exclude))
  end

  defp generate_combinations(%{size: size, sum: sum}) do
    generate_combinations(size, sum, 1)
  end

  defp generate_combinations(size, sum, current) when size == 1, do: [[sum - current + 1]]

  defp generate_combinations(size, sum, current) do
    Enum.reduce(1..9, [], fn i, acc ->
      if i not in current..(sum - current + 1) do
        acc
      else
        [i | current..(sum - current + 1)]
        |> Enum.chunk_every(size)
        |> Enum.map(&Enum.sort/1)
        |> Enum.map(&Enum.reverse/1)
        |> Enum.uniq()
        |> Enum.reduce(acc, fn x, acc ->
          acc ++ generate_combinations(size - 1, sum, i + 1)
        end)
      end
    end)
  end

  defp valid_combination?(combination, exclude) do
    length(combination) == length(Enum.uniq(combination)) and not Enum.any?(exclude, fn x -> x in combination end)
  end
end