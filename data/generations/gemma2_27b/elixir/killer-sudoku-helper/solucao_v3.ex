defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    1..9
    |> Enum.to_list()
    |> Enum.filter(&(&1 not in cage.exclude))
    |> combinations_helper(cage.size, cage.sum)
  end

  defp combinations_helper(numbers, size, sum) when size == 1 do
    Enum.filter(numbers, &(&1 == sum))
  end

  defp combinations_helper(numbers, size, sum) do
    for number <- numbers,
        rest <- combinations_helper(Enum.drop(numbers, Enum.find_index(numbers, &(&1 == number)) + 1), size - 1, sum - number) do
      [number | rest]
    end
  end
end