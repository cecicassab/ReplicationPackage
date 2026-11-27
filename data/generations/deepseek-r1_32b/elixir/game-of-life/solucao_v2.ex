defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    rows = length(matrix)
    if rows == 0, do: []
    cols = length(hd(matrix))
    Enum.map(0..rows-1, fn i ->
      Enum.map(0..cols-1, fn j ->
        current = matrix[i][j]
        neighbors = for di <- [-1, 0, 1], dj <- [-1, 0, 1], do: {i + di, j + dj}
        neighbors = List.delete(neighbors, {i, j})
        valid = Enum.filter(neighbors, fn {x, y} ->
          x >= 0 and x < rows and y >= 0 and y < cols
        end)
        count = Enum.reduce(valid, 0, fn {x, y}, acc ->
          acc + matrix[x][y]
        end)
        if current == 1 do
          if count == 2 or count == 3, do: 1, else: 0
        else
          if count == 3, do: 1, else: 0
        end
      end)
    end)
  end
end