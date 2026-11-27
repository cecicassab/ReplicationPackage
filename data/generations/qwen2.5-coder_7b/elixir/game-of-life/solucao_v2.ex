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
    live_neighbors = count_live_neighbors({x, y}, rows, cols, matrix)
    new_cell = apply_cell_rule(cell, live_neighbors)
    {x, y, new_cell}
  end

  defp apply_cell_rule(cell, live_neighbors) do
    if cell == 1 do
      if live_neighbors in [2, 3], do: 1, else: 0
    else
      if live_neighbors == 3, do: 1, else: 0
    end
  end

  defp count_live_neighbors({x, y}, rows, cols, matrix) do
    directions = [
      {-1, -1}, {-1, 0}, {-1, 1},
      {0, -1},          {0, 1},
      {1, -1}, {1, 0}, {1, 1}
    ]

    directions
    |> Enum.map(&apply_direction(&1, x, y, rows, cols, matrix))
    |> Enum.filter(&(&1 == 1))
    |> length
  end

  defp apply_direction({dx, dy}, x, y, rows, cols, matrix) do
    new_x = x + dx
    new_y = y + dy

    if new_x >= 0 and new_x < cols and new_y >= 0 and new_y < rows do
      Enum.at(Enum.at(matrix, new_y), new_x)
    else
      0
    end
  end
end