defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    rows = length(matrix)
    return [] if rows == 0
    cols = length(matrix[0])
    
    Enum.map_with_index(matrix, fn row, i ->
      Enum.map_with_index(row, fn cell, j ->
        neighbors = for di <- [-1, 0, 1], dj <- [-1, 0, 1], do: {di, dj}
        neighbors = List.delete(neighbors, {0, 0})
        
        valid_neighbors = for {di, dj} <- neighbors,
                              ni = i + di,
                              nj = j + dj,
                              ni >= 0 and ni < rows,
                              nj >= 0 and nj < cols,
                              do: matrix[ni][nj]
        
        count = Enum.sum(valid_neighbors)
        current = cell
        
        if current == 1 do
          if count in [2, 3], do: 1, else: 0
        else
          if count == 3, do: 1, else: 0
        end
      end)
    end)
  end
end