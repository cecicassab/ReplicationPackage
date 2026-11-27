defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    Enum.map(matrix, &process_row(&1, matrix))
  end

  defp process_row(row, matrix) do
    Enum.map(row, &process_cell(&1, matrix))
  end

  defp process_cell(cell, matrix) do
    live_neighbors = count_live_neighbors(cell, matrix)

    case {cell, live_neighbors} do
      {1, 2} -> 1
      {1, 3} -> 1
      {0, 3} -> 1
      _ -> 0
    end
  end

  defp count_live_neighbors(cell, matrix) do
    # TODO: Implement this function
  end
end