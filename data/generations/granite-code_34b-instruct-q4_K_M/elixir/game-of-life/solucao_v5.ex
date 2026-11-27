defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    Enum.map(matrix, &process_row/1)
  end

  defp process_row(row) do
    Enum.map(row, &process_cell/1)
  end

  defp process_cell(cell) do
    cell
  end
end