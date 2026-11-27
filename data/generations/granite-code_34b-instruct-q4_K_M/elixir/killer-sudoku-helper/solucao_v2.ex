defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    {_, combinations} =
      cage
      |> Map.put(:exclude, Enum.sort(cage.exclude))
      |> Map.put(:combinations, [])
      |> Map.put(:max, 9 - cage.size)
      |> Map.put(:min, cage.sum - cage.max)
      |> Map.put(:range, 1..9)
      |> Map.put(:size, cage.size)
      |> Map.put(:sum, cage.sum)
      |> process_combinations()

    combinations
  end

  defp process_combinations(cage) do
    cage =
      if cage.size == 1 do
        cage
        |> Map.update!(:combinations, fn combinations ->
          cage.range
          |> Enum.filter(&(!&1 in cage.exclude))
          |> Enum.filter(&(cage.sum - &1 >= cage.min))
          |> Enum.map(&List.wrap/1)
          |> Enum.concat(combinations)
        end)
      else
        cage
        |> Map.update!(:range, fn range ->
          Enum.filter(range, &(!&1 in cage.exclude))
        end)
        |> Map.update!(:size, fn size ->
          size - 1
        end)

        cage
        |> Map.update!(:range, fn range ->
          Enum.filter(range, &(cage.sum - &1 >= cage.min))
        end)
        |> Map.update!(:sum, fn sum ->
          sum - Enum.max(cage.range)
        end)
        |> process_combinations()
        |> process_combinations()
      end

    cage
  end
end