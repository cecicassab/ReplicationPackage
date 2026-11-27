defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    Enum.map(matrix, & Enum.map(&1, &cell_value(&1, matrix)))
  end

  defp cell_value(1, matrix) do
    live_neighbors(matrix, &(&1 == 1)) >= 2 and live_neighbors(matrix, &(&1 == 1)) <= 3
  end

  defp cell_value(0, matrix) do
    live_neighbors(matrix, &(&1 == 1)) == 3
  end

  defp live_neighbors(matrix, fun) do
    Enum.reduce(matrix, 0, fn(row, acc) ->
      Enum.reduce(row, acc, fn(cell, acc) ->
        if fun.(cell) do
          acc + 1
        else
          acc
        end
      end)
    end)
  end
end