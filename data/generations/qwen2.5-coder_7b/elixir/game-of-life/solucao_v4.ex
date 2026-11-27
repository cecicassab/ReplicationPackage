defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    rows = length(matrix)
    cols = length(hd(matrix))

    matrix
    |> Enum.with_index()
    |> Enum.map(fn {row, i} ->
      Enum.with_index(row)
      |> Enum.map(fn {cell, j} ->
        live_neighbors = count_live_neighbors(matrix, i, j, rows, cols)
        apply_rules(cell, live_neighbors)
      end)
    end)
  end

  defp count_live_neighbors(matrix, i, j, rows, cols) do
    directions = [
      {0, 1}, {1, 1}, {1, 0}, {1, -1},
      {0, -1}, {-1, -1}, {-1, 0}, {-1, 1}
    ]

    directions
    |> Enum.filter(fn {di, dj} ->
      ni = i + di
      nj = j + dj
      ni >= 0 and ni < rows and nj >= 0 and nj < cols and Enum.at(Enum.at(matrix, ni), nj) == 1
    end)
    |> length()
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