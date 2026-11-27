defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    Enum.map(matrix, & Enum.map(&1, &cell_value(&1, matrix)))
  end

  defp cell_value(1, matrix) do
    live_neighbors = count_live_neighbors(matrix, &(&1 == 1))
    if live_neighbors < 2, do: 0, else: 1
  end

  defp cell_value(0, matrix) do
    live_neighbors = count_live_neighbors(matrix, &(&1 == 1))
    if live_neighbors == 3, do: 1, else: 0
  end

  defp count_live_neighbors(matrix, filter) do
    Enum.reduce(matrix, 0, fn(row, acc) ->
      Enum.reduce(row, acc, fn(val, acc) ->
        if filter.(val), do: acc + 1, else: acc
      end)
    end)
  end
end