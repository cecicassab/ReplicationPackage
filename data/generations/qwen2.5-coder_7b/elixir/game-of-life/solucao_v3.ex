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
    |> Enum.map(&Enum.map(&1, fn {cell, {i, j}} ->
      live_neighbors = count_live_neighbors(matrix, rows, cols, i, j)
      apply_rules(cell, live_neighbors)
    end))
  end

  defp count_live_neighbors(matrix, rows, cols, i, j) do
    directions = [
      {0, 1}, {1, 1}, {1, 0}, {1, -1},
      {0, -1}, {-1, -1}, {-1, 0}, {-1, 1}
    ]

    directions
    |> Enum.map(fn {di, dj} -> {i + di, j + dj} end)
    |> Enum.filter(fn {x, y} -> x >= 0 and x < rows and y >= 0 and y < cols end)
    |> Enum.count(&matrix |> Enum.at(&1 |> elem(0)) |> Enum.at(&1 |> elem(1)) == 1/0)
  end

  defp apply_rules(cell, live_neighbors) do
    if cell == 1 and (live_neighbors == 2 or live_neighbors == 3) do
      1
    elsif cell == 0 and live_neighbors == 3 do
      1
    else
      0
    end
  end
end