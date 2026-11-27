defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    rows = length(matrix)
    if rows == 0, do: []
    cols = length(matrix[0])
    Enum.map(matrix, fn row, i ->
      Enum.map(row, fn elem, j ->
        count = count_live_neighbors(matrix, i, j, rows, cols)
        current = elem
        if current == 1 do
          if count == 2 or count == 3, do: 1, else: 0
        else
          if count == 3, do: 1, else: 0
        end
      end)
    end)
  end

  defp count_live_neighbors(matrix, i, j, rows, cols) do
    deltas = [
      {-1, -1}, {-1, 0}, {-1, 1},
      {0, -1},          {0, 1},
      {1, -1},  {1, 0}, {1, 1}
    ]
    Enum.reduce(deltas, 0, fn {di, dj}, acc ->
      x = i + di
      y = j + dj
      if x >= 0 and x < rows and y >= 0 and y < cols do
        acc + (if matrix[x][y] == 1, do: 1, else: 0)
      else
        acc
      end
    end)
  end
end