defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    exclude = cage[:exclude]
    size = cage[:size]
    sum = cage[:sum]

    allowed = (1..9) |> Enum.to_list() -- exclude |> Enum.sort()

    if length(allowed) < size do
      []
    else
      Enum.combinations(allowed, size)
      |> Enum.filter(fn combo -> Enum.sum(combo) == sum end)
    end
  end
end