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

  defp combinations_helper([], _size, _sum), do: []

  defp combinations_helper(nums, size, sum) when size == 1 do
    Enum.filter(nums, &(&1 == sum))
  end

  defp combinations_helper(nums, size, sum) do
    for {head, tail} <- Enum.split(nums, 1),
        combination <- combinations_helper(tail, size - 1, sum - head),
        do: [head | combination]
  end
end