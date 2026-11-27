defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    Enum.map(0..(length(matrix) - 1), fn row ->
      Enum.map(0..(length(matrix) - 1), fn col ->
        live_neighbors = count_live_neighbors(matrix, row, col)
        case {matrix[row][col], live_neighbors} do
          {1, 2} -> 1
          {1, 3} -> 1
          {0, 3} -> 1
          _ -> 0
        end
      end)
    end)
  end

  defp count_live_neighbors(matrix, row, col) do
    Enum.count(for r <- (row - 1)..(row + 1), c <- (col - 1)..(col + 1), r >= 0, r < length(matrix), c >= 0, c < length(matrix), not (r == row and c == col) do
      matrix[r][c]
    end)
  end
end