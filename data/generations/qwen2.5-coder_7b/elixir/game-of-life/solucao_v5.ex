defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    rows = length(matrix)
    cols = length(hd(matrix))

    matrix
    |> Enum.map(&Enum.with_index/1)
    |> Enum.map(&apply_rules(&1, rows, cols))
  end

  defp apply_rules({row, y}, rows, cols) do
    row
    |> Enum.map(&Enum.with_index/1)
    |> Enum.map(&apply_cell_rules(&1, y, rows, cols))
  end

  defp apply_cell_rules({cell, x}, y, rows, cols) do
    live_neighbors = count_live_neighbors({x, y}, rows, cols, &get_cell_value/2, &get_neighbors/2)
    new_cell = apply_cell_rule(cell, live_neighbors)
    {new_cell, x}
  end

  defp apply_cell_rule(cell, live_neighbors) do
    cond do
      cell == 1 and (live_neighbors == 2 or live_neighbors == 3) -> 1
      cell == 0 and live_neighbors == 3 -> 1
      true -> 0
    end
  end

  defp count_live_neighbors({x, y}, rows, cols, get_cell, get_neighbors) do
    get_neighbors({x, y}, rows, cols)
    |> Enum.map(&get_cell.(&1, rows, cols))
    |> Enum.sum()
  end

  defp get_cell_value({x, y}, rows, cols) do
    Enum.at(Enum.at(rows, y), x)
  end

  defp get_neighbors({x, y}, rows, cols) do
    for dx <- -1..1, dy <- -1..1, {dx, dy} != {0, 0}, do: {x + dx, y + dy}
    |> Enum.filter(&in_bounds(&1, rows, cols))
  end

  defp in_bounds({x, y}, rows, cols) do
    x >= 0 and x < cols and y >= 0 and y < rows
  end
end