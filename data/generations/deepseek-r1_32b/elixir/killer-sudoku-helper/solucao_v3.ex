defmodule KillerSudokuHelper do
  @doc """
  Return the possible combinations of `size` distinct numbers from 1-9 excluding `exclude` that sum up to `sum`.
  """
  @spec combinations(cage :: %{exclude: [integer], size: integer, sum: integer}) :: [[integer]]
  def combinations(cage) do
    exclude = cage[:exclude]
    size = cage[:size]
    sum = cage[:sum]

    available = Enum.reject(1..9, fn x -> Enum.member?(exclude, x) end)

    Enum.combination(available, size)
    |> Enum.filter(fn combo -> Enum.sum(combo) == sum end)
  end
end