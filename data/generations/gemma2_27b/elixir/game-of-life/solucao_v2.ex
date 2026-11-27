defmodule GameOfLife do
  @doc """
  Apply the rules of Conway's Game of Life to a grid of cells
  """

  @spec tick(matrix :: list(list(0 | 1))) :: list(list(0 | 1))
  def tick(matrix) do
    Enum.map(0..(length(matrix) - 1), fn row ->
      Enum.map(0..(length(matrix) - 1), fn col ->
        live_neighbors = count_live_neighbors(matrix, row, col)
        cond do
          matrix[row][col] == 1 && (live_neighbors == 2 || live_neighbors == 3) -> 1
          matrix[row][col] == 0 && live_neighbors == 3 -> 1
          true -> 0
        end
      end)
    end)
  end

  defp count_live_neighbors(matrix, row, col) do
    Enum.reduce((-1..1), fn row_offset, acc ->
      Enum.reduce((-1..1), fn col_offset, acc ->
        unless row_offset == 0 && col_offset == 0 do
          new_row = row + row_offset
          new_col = col + col_offset
          if new_row >= 0 && new_row < length(matrix) && new_col >= 0 && new_col < length(matrix) do
            acc + matrix[new_row][new_col]
          else
            acc
          end
        else
          acc
        end
      end, acc)
    end, 0)
  end
end