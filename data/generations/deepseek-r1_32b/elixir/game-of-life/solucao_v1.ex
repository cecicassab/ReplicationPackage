defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    rows = length(matrix)
    return matrix if rows == 0

    cols = length(hd(matrix))
    for i <- 0..(rows - 1) do
      for j <- 0..(cols - 1) do
        neighbors = for di <- [-1, 0, 1], dj <- [-1, 0, 1], do: {di, dj}
        neighbors = Enum.reject(neighbors, fn {di, dj} -> di == 0 and dj == 0 end)
        valid_neighbors = for {di, dj} <- neighbors do
          new_i = i + di
          new_j = j + dj
          if new_i >= 0 and new_i < rows and new_j >= 0 and new_j < cols, do: matrix[new_i][new_j], else: 0
        end
        count = Enum.sum(valid_neighbors)
        current = matrix[i][j]
        next_state = if current == 1 do
          if count == 2 or count == 3, do: 1, else: 0
        else
          if count == 3, do: 1, else: 0
        end
        next_state
      end
    end
  end
end