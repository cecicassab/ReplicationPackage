defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    Enum.map(matrix, fn {row_index, row} ->
      Enum.map(row, fn {col_index, cell} ->
        live_neighbors = count_live_neighbors(matrix, row_index, col_index)
        apply_rules(cell, live_neighbors)
      end)
    end)
  end

  defp count_live_neighbors(matrix, row_index, col_index) do
    for i <- (row_index - 1)..(row_index + 1),
        j <- (col_index - 1)..(col_index + 1),
        not (i == row_index and j == col_index),
        do: get_cell(matrix, i, j),
        into: 0,
        fn cell, acc -> acc + cell end
  end

  defp get_cell(matrix, row_index, col_index) do
    with true <- row_index >= 0 and row_index < length(matrix),
         true <- col_index >= 0 and col_index < length(Enum.at(matrix, row_index)),
         do: Enum.at(Enum.at(matrix, row_index), col_index),
         else: 0
  end

  defp apply_rules(cell, live_neighbors) do
    cond do
      cell == 1 and live_neighbors in [2, 3] -> 1
      cell == 0 and live_neighbors == 3 -> 1
      true -> 0
    end
  end
end